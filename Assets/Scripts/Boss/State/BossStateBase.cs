using UnityEngine;

public class BossStateBase : StateBase
{
    protected Boss_Controller boss;
    public override void Init(IStateMachineOwner owner)
    {
        base.Init(owner);
        boss = (Boss_Controller)owner;
    }

    protected virtual bool CheckAnimationName(string stateName, out float time)
    {
        AnimatorStateInfo nextInfo = boss.Model.Animator.GetNextAnimatorStateInfo(0);

        if (nextInfo.IsName(stateName))
        {
            time = nextInfo.normalizedTime;
            return true;
        }

        AnimatorStateInfo currentInfo = boss.Model.Animator.GetCurrentAnimatorStateInfo(0);
        time = currentInfo.normalizedTime;
        return currentInfo.IsName(stateName);
    }
}
