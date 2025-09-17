using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GuardaFSM : StateMachineManager<GuardaFSM.AIState>
{
    public enum AIState //estados da IA
    {
        Patrol,       
        Investigate,  
        Chase,       
        Arrest,      
        Alert         
    }

    protected override AIState StartingStateKey { get; } = AIState.Patrol;

    //variaveis do guarda
    public float detectionRange = 5f;   
    public float arrestRange = 1.5f;    
    public float moveSpeed = 3f;        

    public Transform originPoint;       // ponto inicial do guarda
    public List<Transform> patrolPoints; //pontos de patrulha

    public int currentPatrolIndex = 0;
    public Transform player;       //referência do player

    //dicionario de estados
    protected override Dictionary<AIState, BaseState<AIState>> States { get; set; } =
        new Dictionary<AIState, BaseState<AIState>>()
        {
            { AIState.Patrol, new PatrolGuardaState(AIState.Patrol)},
            { AIState.Investigate, new InvestigateGuardaState(AIState.Investigate)},
            { AIState.Chase, new ChaseGuardaState(AIState.Chase)},
            { AIState.Arrest, new ArrestGuardaState(AIState.Arrest)},
            { AIState.Alert, new AlertGuardaState(AIState.Alert)},
        };

    protected override void Update()
    {
        player = PlayerInView();
        base.Update();
    }

    #region MétodosAdicionais

    //verifica se o player ta na visão do guarda
    Transform PlayerInView()
    {
        GameObject ladrao = GameObject.FindWithTag("Player");
        if (ladrao == null) return null;

        float distance = Vector3.Distance(transform.position, ladrao.transform.position);
        if (distance <= detectionRange)
        {
            return ladrao.transform;
        }

        return null;
    }

    //movimenta o guarda em direção a um ponto
    public void MoveTowards(Vector3 targetPos)
    {
        Vector3 direction = (targetPos - transform.position).normalized;
        transform.position += direction * (moveSpeed * Time.deltaTime);
    }

    #endregion
}
