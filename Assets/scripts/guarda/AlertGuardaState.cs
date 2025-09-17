using UnityEngine;

public class AlertGuardaState : BaseState<GuardaFSM.AIState>
{
    private GuardaFSM _guarda;
    private float alertTimer;
    private float alertDuration = 5f; 

    public AlertGuardaState(GuardaFSM.AIState key) : base(key)
    {
        StateKey = key;
    }

    public override void EnterState()
    {
        _guarda = (GuardaFSM)MyFsm;
        alertTimer = 0f;
        Debug.Log(" guarda entrou em alerta");
    }

    public override void UpdateState()
    {
        if (_guarda == null) return;
        alertTimer += Time.deltaTime;
    }

    public override GuardaFSM.AIState GetNextState()
    {
        if (_guarda == null) return StateKey;

        if (_guarda.player != null)
        {
            // se avistar o player dnv, persegue
            return GuardaFSM.AIState.Chase;
        }

        if (alertTimer >= alertDuration)
        {
            //passou o tempo =  volta a patrulhar
            return GuardaFSM.AIState.Patrol;
        }

        //continua em alerta
        return StateKey;
    }
}