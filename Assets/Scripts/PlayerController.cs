using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
public float moveSpeed = 5f;

private bool isMoving;
private Vector2 moveInput;
private Animator animator;

public LayerMask solidObjectsLayer;
public LayerMask interactableLayer;

private void Awake()
{
    animator = GetComponent<Animator>();
}

public void HandleUpdate()
{
    if (isMoving) return;

    float x = Input.GetAxisRaw("Horizontal");
    float y = Input.GetAxisRaw("Vertical");

    if (x != 0 || y != 0)
    {
        Vector2 chosenInput;

        if (Mathf.Abs(x) > Mathf.Abs(y))
            chosenInput = new Vector2(x, 0);
        else
            chosenInput = new Vector2(0, y);

        Vector3 targetPos = transform.position;
        targetPos.x += chosenInput.x;
        targetPos.y += chosenInput.y;

        if (!isWalkable(targetPos))
        {
            targetPos = transform.position;
            targetPos.x += chosenInput.x;
            targetPos.y += 0;

            if (!isWalkable(targetPos))
            {
                targetPos = transform.position;
                targetPos.x += 0;
                targetPos.y += chosenInput.y;

                if (!isWalkable(targetPos))
                    return;
            }
        }

        moveInput = chosenInput;

        animator.SetFloat("moveX", moveInput.x);
        animator.SetFloat("moveY", moveInput.y);

        isMoving = true;
        StartCoroutine(Move(targetPos));
    }

    animator.SetBool("isMoving", isMoving);

    if (Input.GetKeyDown(KeyCode.Z))
        Interact();
}

void Interact()
{
  var facingDir = new Vector3(animator.GetFloat("moveX"), animator.GetFloat("moveY"));
  var interactPos = transform.position + facingDir;

//   Debug.DrawLine(transform.position, interactPos, Color.red, 1f);  

var collider = Physics2D.OverlapCircle(interactPos, 0.2f, interactableLayer);
if (collider != null)
        {
            collider.GetComponent<interactable>()?.Interact();
        }

}

IEnumerator Move(Vector3 targetPos)
{
    while (Vector3.Distance(transform.position, targetPos) > 0.001f)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            moveSpeed * Time.deltaTime
        );

        yield return null;
    }

    transform.position = targetPos;
    isMoving = false;
}

private bool isWalkable(Vector3 targetPos)
{
    return Physics2D.OverlapCircle(
        targetPos,
        0.2f,
        solidObjectsLayer | interactableLayer
    ) == null;
}

}
