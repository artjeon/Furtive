using UnityEngine;

public class ArrestGuardaState : BaseState<GuardaFSM.AIState>
{
    private GuardaFSM _guarda;

    public ArrestGuardaState(GuardaFSM.AIState key) : base(key)
    {
        StateKey = key;
    }

    public override void EnterState()
    {
        _guarda = (GuardaFSM)MyFsm;
        Debug.Log("guarda prendeu o ladrão");
    }

    public override void UpdateState()
    {
        if (_guarda == null || _guarda.player == null) return;

     
        float distance = Vector3.Distance(
            _guarda.transform.position,
            _guarda.player.position
        );

        
        
        if (distance <= _guarda.arrestRange)
        {
            Debug.Log("ladrão capturado");

            //reseta a cena depois de capturar
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );

        }
    }

    public override GuardaFSM.AIState GetNextState()
    {
        if (_guarda == null) return StateKey;

        if (_guarda.player == null)
        {
            return GuardaFSM.AIState.Patrol;
        }

        return StateKey;
    }
}