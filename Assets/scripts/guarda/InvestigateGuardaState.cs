using UnityEngine;

public class InvestigateGuardaState : BaseState<GuardaFSM.AIState>
{
   private GuardaFSM _guarda;

   public InvestigateGuardaState(GuardaFSM.AIState key) : base(key)
   {
      StateKey = key; 
   }

   public override void EnterState()
   {
      _guarda = (GuardaFSM)MyFsm;
      Debug.Log("guarda esta investigando...");
   }

   public override void UpdateState()
   {
      if (_guarda == null) return;
      
      //se tem algo suspeito vai ate la
      if (_guarda.player != null)
      {
         _guarda.MoveTowards(_guarda.player.position);
      }
      base.UpdateState();
   }

   public override GuardaFSM.AIState GetNextState()
   {
      if(_guarda==null) return StateKey;
      if (_guarda.player == null) 
      {
         //nada encontrado = patrulha
         return GuardaFSM.AIState.Patrol;
      }
      //se estiver perto do suspeito, confirma e perseguir
      float distancie = Vector3.Distance(
         _guarda.transform.position,
         _guarda.player.position);

      if (distancie<= _guarda.detectionRange/2f)
      {
         return GuardaFSM.AIState.Chase;
      }

        //continua investigando
        return StateKey;
   }
   
}
