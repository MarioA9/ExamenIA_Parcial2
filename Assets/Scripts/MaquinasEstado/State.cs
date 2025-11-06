using System.Collections.Generic;
using UnityEngine;

public abstract class State : ScriptableObject
{
    [Header("Transiciones")]
    public List<Transition> transitions = new();

    public abstract void EnterState(StateMachine fsm);
    public abstract void UpdateState(StateMachine fsm);
    public abstract void ExitState(StateMachine fsm);

    public virtual void CheckTransitions(StateMachine fsm)
    {
        foreach (var t in transitions)
        {
            if (t.condition != null && t.state != null)
            {
                if (t.condition.Check(fsm))
                {
                    Debug.Log($"{fsm.name}: Transición activada → {t.state.name}");
                    fsm.ChangeState(t.state);
                    break;
                }
            }
        }
    }
}