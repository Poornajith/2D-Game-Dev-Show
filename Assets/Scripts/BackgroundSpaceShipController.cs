using UnityEngine;

public class BackgroundSpaceShipController : MonoBehaviour
{
    [SerializeField] private Transform startingPoint;
    [SerializeField] private Transform endingPoint;
    [SerializeField] private float speed;

    private void Update()
    {
        if(transform.position.x == endingPoint.position.x)
        {
            transform.position = startingPoint.position;
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, endingPoint.position, speed * Time.deltaTime);
        }
    }
}
