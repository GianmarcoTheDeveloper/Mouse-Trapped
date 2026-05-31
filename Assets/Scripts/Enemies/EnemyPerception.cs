using JetBrains.Annotations;
using System.Collections;
using UnityEngine;

public class EnemyPerception : MonoBehaviour
{
    [SerializeField] SphereCollider SightRange;
    [SerializeField] float fovAngle;

    public bool isInRange {  get; private set; }
    public bool canSeeTarget { get; private set; }
    public Transform currTarget { get; private set; }

    private Coroutine perceptionCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && perceptionCoroutine == null)
        {
            isInRange = true;
            perceptionCoroutine = StartCoroutine(CheckPlayerPosition());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && perceptionCoroutine != null)
        {
            StopCoroutine(perceptionCoroutine);
            perceptionCoroutine = null;
            isInRange = false;
            currTarget = null;
            canSeeTarget = false;
        }
    }

    public IEnumerator CheckPlayerPosition()
    {

        while (isInRange)
        {

            currTarget = null;
            canSeeTarget = false;

            Collider[] enemiesInRange = Physics.OverlapSphere(transform.position, SightRange.radius * transform.lossyScale.x);


            foreach (Collider c in enemiesInRange)
            {
                if (!c.CompareTag("Player")) continue;

                float angleToTarget = Vector3.Angle(transform.forward, c.transform.position - transform.position);
                if (!(Mathf.Abs(angleToTarget) < fovAngle / 2)) continue;


                if (!IsPlayerInView(c))
                {
                    currTarget = null;
                    canSeeTarget = false;
                    continue;
                }

                currTarget = c.transform;
                canSeeTarget = true;
                break;
            }

            yield return new WaitForSeconds(.2f);
        }

    }


    private bool IsPlayerInView(Collider player)
    {
        RaycastHit hit;
        Vector3 raycastTargetPosition = new Vector3(0, .25f, 0) + player.transform.position;
        Vector3 direction = raycastTargetPosition - transform.position;

        if (!Physics.Raycast(transform.position, raycastTargetPosition - transform.position, out hit, direction.magnitude))
        {
            return false;
        }

        return hit.collider.transform.gameObject == player.gameObject;
    }
}
