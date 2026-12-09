# FLK Traffic tarixini saqlash

Bu workflow `alidstudio-games/FLK-A-New-Mission` repo Traffic ko‘rsatkichlarini GitHub REST API orqali oladi va tarixni `traffic/github-traffic-history.json` faylida saqlaydi.

## Nimalar qayd etiladi

- `daily`: API bergan har bir UTC kun uchun ko‘rishlar, noyob tashrifchilar, klonlashlar va noyob klonlovchilar. Har ishga tushganda oxirgi 14 kun ichidagi mavjud kunlar qayta olinib, avvalgi yozuvlar yangilanadi; undan eski kunlar faylda qoladi.
- `snapshots`: har bir UTC kunda olingan umumiy Traffic raqamlari va aniq yig‘ilgan vaqt. Bular GitHub ko‘rsatadigan 14 kunlik oynaning jami hisoblaridir.

GitHub API faqat oxirgi 14 kun ma’lumotini beradi. Workflow yoqilgan kungacha bo‘lgan, API oynasidan tashqaridagi ma’lumotni keyin tiklab bo‘lmaydi. `unique_visitors` va `unique_cloners` kunlik yoki 14 kunlik alohida ko‘rsatkichlardir; ularni qo‘shib umrbo‘yi noyob odamlar sonini hisoblab bo‘lmaydi.

## Ish jadvali

Workflow har kuni **03:17 UTC** da ishlaydi, bu Toshkent vaqti bilan **08:17**. Har kuni bir necha marta ishlashi uchun `workflow_dispatch` orqali qo‘lda ham boshlash mumkin. Jadval GitHub Actions orqali boshqariladi va repo default branch’ida ishlaydi.

## Bir martalik sozlash

Traffic API uchun GitHub’ning o‘zi `GITHUB_TOKEN` bilan yetarli ruxsat bermaydi: endpointlar `Administration: read` talab qiladi. Shu sabab faqat Traffic’ni o‘qiydigan nozik ruxsatli token Actions secret sifatida saqlanadi. Tarix faylini repoga yozishda esa workflow alohida `GITHUB_TOKEN`dan foydalanadi.

1. GitHub’da shu repo uchun **fine-grained personal access token** yarating. Resurs egasi sifatida `alidstudio-games`ni, faqat `FLK-A-New-Mission` repo’ni tanlang va **Repository permissions → Administration → Read-only** bering. `Contents` ruxsatini bu token uchun yoqmang. Tashkilot tasdig‘i talab qilinsa, tokenni tashkilot siyosatiga muvofiq tasdiqlang.
2. Repo’da **Settings → Secrets and variables → Actions → New repository secret** bo‘limini oching. Secret nomini `TRAFFIC_API_TOKEN` deb belgilang va token qiymatini faqat GitHub’ning shu oynasiga kiriting. Uni chatga, repodagi faylga yoki workflow loglariga joylamang.
3. Workflow fayli default branch’ga tushgach, repo’dagi **Actions → GitHub Traffic tarixini saqlash → Run workflow** orqali birinchi yozuvni boshlang. Keyingi ishga tushishlar avtomatik bo‘ladi.

Workflow’da `contents: write` faqat tarix JSON faylini commit qilish uchun berilgan. `TRAFFIC_API_TOKEN` esa faqat Traffic API’ni o‘qiydi. Token yoki API javoblari logga chiqarilmaydi. Branch qoidalari Actions commitiga to‘sqinlik qilsa, `Actions` sahifasidagi xato sababini ko‘ring; bu hujjat repo sozlamalarini o‘zgartirmaydi.

## Ko‘rinish va maxfiylik

Traffic API anonim jamlangan sonlarni beradi; bu yechim tashrifchilar nomi yoki IP manzillarini yig‘maydi. Agar repo hammaga ochiq bo‘lsa, `traffic/github-traffic-history.json` ham repo bilan birga ommaga ko‘rinadi.

## Rasmiy hujjatlar

- [Repo Traffic REST API](https://docs.github.com/en/rest/metrics/traffic)
- [GitHub Actions workflow sintaksisi va `GITHUB_TOKEN` ruxsatlari](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [Repo secrets yaratish](https://docs.github.com/en/actions/security-for-github-actions/security-guides/using-secrets-in-github-actions)
- [Schedule hodisasi](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#schedule)