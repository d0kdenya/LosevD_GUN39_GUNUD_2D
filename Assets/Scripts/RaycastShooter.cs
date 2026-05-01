using UnityEngine;

public class RaycastShooter : MonoBehaviour
{
   public float RayLength = 5f;

   public LayerMask TargetLayer;
   
   public Color HitColor = Color.green;

   public Color MissColor = Color.red;

   private void Update()
   {
      Vector2 direction = transform.right;

      RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, RayLength, TargetLayer);

      Color rayColor = MissColor;

      if (hit.collider != null)
      {
         rayColor = HitColor;

         Debug.Log("Луч попал в объект: " + hit.collider.name);
      }

      Debug.DrawRay(transform.position, direction * RayLength, rayColor);
   }
}
