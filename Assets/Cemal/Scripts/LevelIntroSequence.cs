using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelIntroSequence : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Transform silhouette;
    [SerializeField] private List<Transform> waypoints = new List<Transform>();
    [SerializeField] private GameObject openDoor;
    [SerializeField] private GameObject closedDoor;
    [SerializeField] private float runSpeed = 4f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip doorCloseClip;
    [SerializeField] private float unlockDelay = 0.5f;
    [SerializeField] private Animator playerAnimator;

    private void Start()
    {
        StartCoroutine(PlayIntroSequence());
    }

    private IEnumerator PlayIntroSequence()
    {
        SetPlayerControl(false);

        if (silhouette != null && waypoints != null && waypoints.Count > 0)
        {
            for (int i = 0; i < waypoints.Count; i++)
            {
                Transform currentWaypoint = waypoints[i];
                if (currentWaypoint == null)
                {
                    continue;
                }

                while (Vector2.Distance(silhouette.position, currentWaypoint.position) > 0.01f)
                {
                    UpdateSilhouetteFacing(currentWaypoint.position);

                    silhouette.position = Vector2.MoveTowards(
                        silhouette.position,
                        currentWaypoint.position,
                        runSpeed * Time.deltaTime);

                    yield return null;
                }
            }

            silhouette.gameObject.SetActive(false);
        }

        if (openDoor != null)
        {
            openDoor.SetActive(false);
        }

        if (closedDoor != null)
        {
            closedDoor.SetActive(true);
        }

        if (audioSource != null && doorCloseClip != null)
        {
            audioSource.PlayOneShot(doorCloseClip);
        }

        yield return new WaitForSeconds(unlockDelay);

        SetPlayerControl(true);
    }

    private void SetPlayerControl(bool isEnabled)
{
    if (playerController != null)
    {
        playerController.enabled = isEnabled;
    }

    if (playerAnimator != null)
    {
        playerAnimator.SetFloat("Speed", 0f);
        playerAnimator.SetBool("IsGrounded", true);
        playerAnimator.SetFloat("VerticalVelocity", 0f);

        if (!isEnabled)
        {
            playerAnimator.Play("Player_Idle", 0, 0f);
        }
    }

    Rigidbody2D rb = playerController != null 
        ? playerController.GetComponent<Rigidbody2D>() 
        : null;

    if (rb != null && !isEnabled)
    {
        rb.linearVelocity = Vector2.zero;
    }
}

    private void UpdateSilhouetteFacing(Vector3 targetPosition)
    {
        float directionX = targetPosition.x - silhouette.position.x;
        if (Mathf.Abs(directionX) <= 0.001f)
        {
            return;
        }

        Vector3 scale = silhouette.localScale;
        scale.x = Mathf.Abs(scale.x) * (directionX > 0f ? 1f : -1f);
        silhouette.localScale = scale;
    }
}
