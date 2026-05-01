using UnityEngine;

public class RaycastMaterial : MonoBehaviour
{
   public float RayDistance = 10f;

   public LayerMask TargetLayer;

   public Material NewMaterial;
   
   private void Update()
   {
      // Получаем позицию мыши
      Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

      // Вычисляем направление от игрока к мыши
      Vector2 direction = (mousePosition - (Vector2)transform.position).normalized;

      RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, RayDistance, TargetLayer);

      Debug.DrawRay(transform.position, direction * RayDistance, Color.red);

      if (hit.collider != null)
      {
         Debug.Log("Попадание в: " + hit.collider.gameObject.name);

         if (Input.GetMouseButton(0))
         {
            SpriteRenderer spriteRenderer = hit.collider.GetComponent<SpriteRenderer>();

            if (spriteRenderer != null)
            {
               spriteRenderer.material = NewMaterial;
            }
         }
      }
      else
      {
         Debug.Log("Промах!");
      }

   }
}