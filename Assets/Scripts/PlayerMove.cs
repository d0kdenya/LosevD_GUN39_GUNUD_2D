using UnityEngine;
using UnityEngine.Tilemaps;

//[RequireComponent(typeof(Tilemap))]
public class PlayerMove : MonoBehaviour
{
   [SerializeField]
   private Transform _palyer;

   [SerializeField]
   private Tilemap _map;

   private Camera _camera;

   private void Start()
   {
      _camera = Camera.main;
   }

   private void Update()
   {
      if (Input.GetMouseButtonDown(0))
      {
         Vector3 clickWorldPosition = _camera.ScreenToWorldPoint(Input.mousePosition);
         Vector3Int clickCellPosition = _map.WorldToCell(clickWorldPosition);

         _palyer.transform.position = clickCellPosition;
      }
   }
}
