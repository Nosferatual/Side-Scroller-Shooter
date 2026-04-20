using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityUnlock : MonoBehaviour
{
    public bool UnlockDoubleJump, UnlockDash, UnlockBecomeBall, UnlockDropBomb;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            PlayerAbilityTracker player = other.GetComponentInParent<PlayerAbilityTracker>();

            if(UnlockDoubleJump)
            {
                player.CanDoubleJump = true;
            }

            if(UnlockDash)
            {
                player.CanDash = true;
            }

            if(UnlockBecomeBall)
            {
                player.CanBecomeBall = true;
            }

            if(UnlockDropBomb)
            {
                player.CanDropBomb = true;
            }

            Destroy(gameObject);
        }
    }
}
