using MilaGarageLite.Models;
using MilaGarageLite.Utils;
using SDG.Unturned;
using System.Collections;
using UnityEngine;

namespace MilaGarageLite.Components
{
    public class MilaBarricadeInitializer : MonoBehaviour
    {
        public InteractableVehicle ParentVehicle;
        public VehicleBarricade SavedBarricadeInfo;
        public BarricadeDrop TheBarricadeDrop;

        private void Start()
        {
            StartCoroutine(InitializeBarricade());
        }

        private IEnumerator InitializeBarricade()
        {
            if (ParentVehicle == null || SavedBarricadeInfo == null || TheBarricadeDrop == null)
            {
                Destroy(this);
                yield break;
            }

            yield return new WaitForFixedUpdate();

            Vector3 targetWorldPosition = ParentVehicle.transform.TransformPoint(SavedBarricadeInfo.Position);
            Quaternion targetWorldRotation = ParentVehicle.transform.rotation * SavedBarricadeInfo.Rotation;
            BarricadeManager.ServerSetBarricadeTransform(TheBarricadeDrop.model, targetWorldPosition, targetWorldRotation);

            var serversideData = TheBarricadeDrop.GetServersideData();
            if (serversideData != null && SavedBarricadeInfo.Health < TheBarricadeDrop.asset.health)
            {
                serversideData.barricade.health = SavedBarricadeInfo.Health;
            }

            if (SavedBarricadeInfo.Items != null && SavedBarricadeInfo.Items.Count > 0 && TheBarricadeDrop.interactable is InteractableStorage storage)
            {
                storage.items.clear();
                yield return null;
                foreach (var itemInfo in SavedBarricadeInfo.Items)
                {
                    Item newItem = new Item(itemInfo.ItemID, itemInfo.Amount, itemInfo.Quality, itemInfo.State);
                    storage.items.addItem(itemInfo.Pos_X, itemInfo.Pos_Y, itemInfo.Rotation, newItem);
                }
            }

            Destroy(this);
        }
    }
}