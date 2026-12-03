using UnityEngine;

public class TeamMember : MonoBehaviour
{
    [SerializeField] private TeamType teamType;

    public TeamType Team => teamType;
}
