"""GitHub Traffic ko‘rsatkichlarini xavfsiz tarzda tarix fayliga qo‘shadi."""

from __future__ import annotations

import json
import os
import sys
import tempfile
from datetime import datetime, timezone
from pathlib import Path
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen

EXPECTED_REPOSITORY = "alidstudio-games/FLK-A-New-Mission"
API_VERSION = "2026-03-10"
API_ROOT = "https://api.github.com"
HISTORY_PATH = Path(__file__).resolve().parents[1] / "traffic" / "github-traffic-history.json"


def utc_timestamp(value: str) -> datetime:
    parsed = datetime.fromisoformat(value.replace("Z", "+00:00"))
    if parsed.tzinfo is None:
        raise ValueError("API vaqt belgisi UTC vaqt zonasiga ega emas.")
    return parsed.astimezone(timezone.utc)


def nonnegative_integer(value: object, field: str) -> int:
    if isinstance(value, bool) or not isinstance(value, int) or value < 0:
        raise ValueError(f"GitHub API javobidagi {field} maydoni yaroqsiz.")
    return value


def get_traffic(token: str, repository: str, endpoint: str) -> dict[str, object]:
    request = Request(
        f"{API_ROOT}/repos/{repository}/traffic/{endpoint}",
        headers={
            "Accept": "application/vnd.github+json",
            "Authorization": f"Bearer {token}",
            "X-GitHub-Api-Version": API_VERSION,
            "User-Agent": "flk-traffic-history-workflow",
        },
    )
    try:
        with urlopen(request, timeout=30) as response:
            payload = json.load(response)
    except HTTPError as error:
        if error.code == 403:
            raise SystemExit(
                "GitHub Traffic API 403 qaytardi. TRAFFIC_API_TOKEN uchun shu repo ustida "
                "Administration: read ruxsatini tekshiring."
            ) from None
        if error.code == 404:
            raise SystemExit(
                "GitHub Traffic API 404 qaytardi. Repo nomi va Traffic mavjudligini tekshiring."
            ) from None
        raise SystemExit(f"GitHub Traffic API so‘rovi xato bilan tugadi (HTTP {error.code}).") from None
    except URLError:
        raise SystemExit("GitHub Traffic API bilan aloqa o‘rnatilmadi.") from None
    except TimeoutError:
        raise SystemExit("GitHub Traffic API so‘rovi vaqtida javob bermadi.") from None

    if not isinstance(payload, dict):
        raise SystemExit("GitHub Traffic API kutilgan JSON obyektini qaytarmadi.")
    return payload


def add_daily_values(
    daily_by_date: dict[str, dict[str, object]],
    payload: dict[str, object],
    collection_name: str,
    count_name: str,
    unique_name: str,
    collected_at: str,
) -> None:
    entries = payload.get(collection_name)
    if not isinstance(entries, list):
        raise ValueError(f"GitHub API javobidagi {collection_name} ro‘yxati topilmadi.")

    for entry in entries:
        if not isinstance(entry, dict):
            raise ValueError("GitHub API kunlik yozuvlaridan biri yaroqsiz.")
        timestamp = entry.get("timestamp")
        if not isinstance(timestamp, str):
            raise ValueError("GitHub API kunlik yozuvida timestamp yo‘q.")
        date_utc = utc_timestamp(timestamp).date().isoformat()
        row = daily_by_date.setdefault(
            date_utc,
            {
                "date_utc": date_utc,
                "views": None,
                "unique_visitors": None,
                "clones": None,
                "unique_cloners": None,
                "first_collected_at_utc": collected_at,
                "last_collected_at_utc": collected_at,
            },
        )
        row[count_name] = nonnegative_integer(entry.get("count"), count_name)
        row[unique_name] = nonnegative_integer(entry.get("uniques"), unique_name)
        row.setdefault("first_collected_at_utc", collected_at)
        row["last_collected_at_utc"] = collected_at


def load_history(repository: str) -> dict[str, object]:
    if not HISTORY_PATH.exists():
        return {
            "schema_version": 1,
            "repository": repository,
            "source": "GitHub REST Traffic API",
            "timezone": "UTC",
            "daily": [],
            "snapshots": [],
        }

    try:
        history = json.loads(HISTORY_PATH.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as error:
        raise SystemExit("Mavjud Traffic tarixi JSON faylini o‘qib bo‘lmadi; fayl o‘zgartirilmadi.") from error

    if not isinstance(history, dict) or history.get("schema_version") != 1:
        raise SystemExit("Traffic tarixi faylining tuzilmasi tanilmadi; fayl o‘zgartirilmadi.")
    if history.get("repository") != repository:
        raise SystemExit("Traffic tarixi boshqa repo uchun yaratilgan; fayl o‘zgartirilmadi.")
    if not isinstance(history.get("daily"), list) or not isinstance(history.get("snapshots"), list):
        raise SystemExit("Traffic tarixi ro‘yxatlari yaroqsiz; fayl o‘zgartirilmadi.")
    return history


def write_history(history: dict[str, object]) -> None:
    HISTORY_PATH.parent.mkdir(parents=True, exist_ok=True)
    contents = json.dumps(history, ensure_ascii=False, indent=2) + "\n"
    temp_name: str | None = None
    try:
        with tempfile.NamedTemporaryFile(
            mode="w",
            encoding="utf-8",
            newline="\n",
            dir=HISTORY_PATH.parent,
            prefix="github-traffic-history-",
            suffix=".tmp",
            delete=False,
        ) as temp_file:
            temp_name = temp_file.name
            temp_file.write(contents)
        Path(temp_name).replace(HISTORY_PATH)
    finally:
        if temp_name and Path(temp_name).exists():
            Path(temp_name).unlink()


def main() -> int:
    token = os.environ.get("TRAFFIC_API_TOKEN", "").strip()
    if not token:
        raise SystemExit("TRAFFIC_API_TOKEN Actions secret topilmadi.")

    repository = os.environ.get("GITHUB_REPOSITORY", "").strip()
    if repository.casefold() != EXPECTED_REPOSITORY.casefold():
        raise SystemExit("Workflow kutilgan FLK repo ichida ishga tushmadi.")

    views = get_traffic(token, repository, "views")
    clones = get_traffic(token, repository, "clones")
    collected_at = datetime.now(timezone.utc).replace(microsecond=0).isoformat().replace("+00:00", "Z")

    snapshot = {
        "snapshot_date_utc": collected_at[:10],
        "captured_at_utc": collected_at,
        "window_days": 14,
        "views": nonnegative_integer(views.get("count"), "views.count"),
        "unique_visitors": nonnegative_integer(views.get("uniques"), "views.uniques"),
        "clones": nonnegative_integer(clones.get("count"), "clones.count"),
        "unique_cloners": nonnegative_integer(clones.get("uniques"), "clones.uniques"),
    }

    history = load_history(repository)
    daily_by_date: dict[str, dict[str, object]] = {}
    for row in history["daily"]:
        if not isinstance(row, dict) or not isinstance(row.get("date_utc"), str):
            raise SystemExit("Traffic tarixidagi kunlik yozuv yaroqsiz; fayl o‘zgartirilmadi.")
        daily_by_date[row["date_utc"]] = row

    add_daily_values(daily_by_date, views, "views", "views", "unique_visitors", collected_at)
    add_daily_values(daily_by_date, clones, "clones", "clones", "unique_cloners", collected_at)

    snapshots_by_date: dict[str, dict[str, object]] = {}
    for row in history["snapshots"]:
        if not isinstance(row, dict) or not isinstance(row.get("snapshot_date_utc"), str):
            raise SystemExit("Traffic tarixidagi snapshot yaroqsiz; fayl o‘zgartirilmadi.")
        snapshots_by_date[row["snapshot_date_utc"]] = row
    snapshots_by_date[snapshot["snapshot_date_utc"]] = snapshot

    history["updated_at_utc"] = collected_at
    history["daily"] = [daily_by_date[key] for key in sorted(daily_by_date)]
    history["snapshots"] = [snapshots_by_date[key] for key in sorted(snapshots_by_date)]
    write_history(history)
    print(f"Traffic tarixi yangilandi: {snapshot['snapshot_date_utc']} UTC; {len(daily_by_date)} kunlik yozuv.")
    return 0


if __name__ == "__main__":
    sys.exit(main())