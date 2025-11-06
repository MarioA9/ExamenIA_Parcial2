using UnityEngine;

[CreateAssetMenu(fileName = "HitTagCondition", menuName = "FSM/Conditions/HitTagCondition")]
public class HitTagCondition : Condition
{
    [Header("Tag del objeto que activa el cambio de dirección")]
    public string targetTag = "Player";

    public override bool Check(StateMachine stateMachine)
    {
   

        return false;
    }
}
