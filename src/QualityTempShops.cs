using BepInEx;
using ItemQualities;
using RoR2;
using RoR2.ContentManagement;
using RoR2BepInExPack.GameAssetPaths.Version_1_39_0;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace QualityTempShops;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]

public class QualityTempShops : BaseUnityPlugin
{
    public const string PluginGUID = PluginAuthor + "." + PluginName;
    public const string PluginAuthor = "Onyx";
    public const string PluginName = "QualityTempShops";
    public const string PluginVersion = "1.0.1";

	public void Awake()
    {
		Log.Init(Logger);

	    AssetReferenceT<GameObject> prefab = new(RoR2_DLC3_TemporaryItemsDistributor.TemporaryItemsShopTerminal_prefab);
        AssetAsyncReferenceManager<GameObject>.LoadAsset(prefab).Completed += (x) =>
        {
			if (x.Result.TryGetComponent(out PickupDistributorBehavior pickupDistributorBehavior))
			{
				QualityPickupDropTable qualityTempDropTable = new QualityPickupDropTable();
				qualityTempDropTable.RequiredItemTags = new ItemTag[1];
				qualityTempDropTable.RequiredItemTags[0] = ItemTag.CanBeTemporary;
				pickupDistributorBehavior.dropTable = qualityTempDropTable;
			}
			if (x.Result.TryGetComponent(out PurchaseInteraction purchaseInteraction))
			{
				purchaseInteraction.cost = 50;
			}
			x.Result.AddComponent<DynamicPriceScaling>();
		};
	}
}

public class DynamicPriceScaling : MonoBehaviour
{
	void Start()
	{
		PurchaseInteraction purchaseInteraction = GetComponent<PurchaseInteraction>();
		PickupDistributorBehavior pickupDistributorBehavior = GetComponent<PickupDistributorBehavior>();
		if (!purchaseInteraction)
			return;
		if (!pickupDistributorBehavior)
			return;

		if (NetworkServer.active)
		{
			int costCoeff = (int)QualityCatalog.GetQualityTier(pickupDistributorBehavior.pickup.pickupIndex) + 2;
			purchaseInteraction.Networkcost = purchaseInteraction.cost * costCoeff;
			purchaseInteraction.solitudeCost = purchaseInteraction.cost;
		}
	}
}
