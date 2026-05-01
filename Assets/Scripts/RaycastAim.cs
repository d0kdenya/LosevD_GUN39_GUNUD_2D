using UnityEngine;

public class RaycastAim : MonoBehaviour
{
   public float RayDistance = 10f;

   public LayerMask TargetLayer;

   public Color HitColor = Color.green;

   public Color MissColor = Color.red;

   private void Update()
   {
      // Получаем позицию мыши
      Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

      // Вычисляем направление от игрока к мыши
      Vector2 direction = (mousePosition - (Vector2)transform.position).normalized;

      RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, RayDistance, TargetLayer);

      Color rayColor = MissColor;

      if (hit.collider != null)
      {
         Debug.Log("Попадание в: " + hit.collider.gameObject.name);

         rayColor = HitColor;
      }
      else
      {
         Debug.Log("Промах!");
      }

      Debug.DrawRay(transform.position, direction * RayDistance, rayColor);
   }
}