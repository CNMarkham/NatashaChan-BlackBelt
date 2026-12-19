using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MazeEnemyAI: MonoBehaviour
{
    public Transform player;
    public Transform[] checkpoints;
    private NavMeshAgent agent;
    public float moveSpeed = 3f;
    private int currentCheckpointIndex = 0;
    private int index = 0;
    private float timer = 0f;
    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (checkpoints.Length > 0)
        {
            index = Random.Range(0, checkpoints.Length);
        }
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(player.position, transform.position);
        if (distance <= 30f)
        {
            agent.SetDestination(player.position);
            moveSpeed = 5f;
        }
        else
        {
            agent.SetDestination(checkpoints[index].position);

            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                timer += Time.deltaTime;
                if (timer >= 2f)
                {
                    // Pick a random checkpoint from the list
                    index = Random.Range(0, checkpoints.Length);
                    timer = 0f;

                }

                
            }
    
        }

    }
}
