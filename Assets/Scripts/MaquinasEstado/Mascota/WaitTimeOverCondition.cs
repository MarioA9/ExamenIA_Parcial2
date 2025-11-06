using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Conditions/WaitTimeOverCondition")]
public class WaitTimeOverCondition : Condition
{
    public float requiredTime = 3f; // el tiempo que debe haber pasado

    public override bool Check(StateMachine fsm)
    {
        float currentTime = fsm.blackboard.Get<float>("WaitTimer");
        return currentTime >= requiredTime;
    }
}