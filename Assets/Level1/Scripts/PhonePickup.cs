
using UnityEngine;
using System.Collections;

public class PhonePickup : MonoBehaviour
{
    [Header("Phone")]
    public Transform phone;
    public Transform phoneBody;
    public Transform phoneHoldPoint;

    [Header("Pickup Notification")]
    public SingleNotification pickupNotification;

    [Header("Player")]
    public Animator rayyanAnimator;
    public float pickupDistance = 2f;

    [Header("Collection HUD")]
    public ItemCollectionHUD itemCollectionHUD;

    private bool phonePickedUp = false;
    private bool notificationShown = false;

    private void Update()
    {
        if (phonePickedUp)
            return;

        float distance = Vector3.Distance(
            rayyanAnimator.transform.position,
            phone.position
        );

        if (distance <= pickupDistance)
        {
            if (!notificationShown)
            {
                notificationShown = true;

                if (pickupNotification != null)
                    StartCoroutine(pickupNotification.ShowNotification());
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                PickUpPhone();
            }
        }
    }

    private void PickUpPhone()
    {
        phonePickedUp = true;

        Vector3 bodyOffset = phoneBody.localPosition;

        phone.SetParent(phoneHoldPoint, false);
        phone.localPosition = -bodyOffset;
        phone.localRotation = Quaternion.identity;

        Collider phoneCollider = phone.GetComponent<Collider>();

        if (phoneCollider != null)
            phoneCollider.enabled = false;

        rayyanAnimator.SetTrigger("CheckPhone");

        StartCoroutine(WaitForPhoneAnimation());

        Debug.Log("Rayyan picked up the phone!");
    }

    private IEnumerator WaitForPhoneAnimation()
    {
        while (!rayyanAnimator.GetCurrentAnimatorStateInfo(0)
            .IsName("CheckPhone"))
        {
            yield return null;
        }

        while (rayyanAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        if (itemCollectionHUD != null)
        {
            itemCollectionHUD.ShowHUD();
        }
    }
}
