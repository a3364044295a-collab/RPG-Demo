using UnityEngine;

public class Boss_IdleState : BossStateBase
{
    public override void Enter()
    {
        boss.PlayerAnimation("Idle");
    }

    public override void Update()
    {
        boss.CharacterController.Move(new Vector3(0, -9.8f * Time.deltaTime, 0));
    }
}
