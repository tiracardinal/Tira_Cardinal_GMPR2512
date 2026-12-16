using UnityEngine;

public class Flames : MonoBehaviour
{
    [SerializeField] LayerMask mask;
    private float rotationSpeed = 60f;
    private float rayDistance = 5.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

        RaycastHit2D[] hit = Physics2D.RaycastAll(transform.position, transform.right, rayDistance, mask);

        foreach (RaycastHit2D element in hit)
        {
            //Debug.Log(element.transform.name);
            if (element.transform.CompareTag("Player"))
            {
                //element.transform.gameObject.BroadcastMessage("ResetPlayer", SendMessageOptions.DontRequireReceiver);
                PlayerMovement player = element.transform.GetComponent<PlayerMovement>();
                if (player != null)
                    player.Die();
            }
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.right * rayDistance);
    }
}
