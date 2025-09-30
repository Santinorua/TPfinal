using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class AgentScript : MonoBehaviour
{
    NavMeshAgent agent;
    [SerializeField] Transform[] targetTR;
    [SerializeField] Transform playerTR;
    [SerializeField] Animator anim;
    [SerializeField] float velocity;
    [SerializeField] Transform raycastOrigin;
    Transform currentTarget;
    int currentIndex = 0;
    [SerializeField] float detectionRange;
    float timer = 0;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    // Start is called before the first frame update
    void Start()
    {
        currentTarget = targetTR[0];
    }

    // Update is called once per frame
    void Update()
    {
        agent.destination = currentTarget.position;
        velocity = agent.velocity.magnitude;
        anim.SetFloat("Speed",velocity);
        if(!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            if(currentTarget == playerTR)
            {
                SceneManager.LoadScene("Pantalla de Muerte");
            }
            else
            {
                ChangeTarget();
                agent.destination = currentTarget.position;
            }
                
        }

        timer += Time.deltaTime;

        // Detectar player
        RaycastHit hitInfo;
        if(Physics.Raycast(raycastOrigin.transform.position , raycastOrigin.transform.forward, out hitInfo , detectionRange))
        {
            if(hitInfo.collider.name == "Player")
            {
                currentTarget = playerTR;
                agent.destination = currentTarget.position;
                timer = 0;
            }
        }

        if(currentTarget == playerTR && timer >= 2f)
        {
            ChangeTarget();
            agent.destination = currentTarget.position;
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(raycastOrigin.transform.position, raycastOrigin.transform.forward * detectionRange);
    }

    void ChangeTarget()
    {
        currentIndex++;
        currentIndex = currentIndex % targetTR.Length;
        currentTarget = targetTR[currentIndex];
    }
}
