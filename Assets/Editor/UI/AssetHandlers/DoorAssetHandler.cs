namespace ParkitectAssetEditor.UI.AssetHandlers
{
    /// <summary>
    /// Handles custom doors. A door behaves like a deco whose wall blocks the back face.
    /// Loaded in-game by the EssentialLoader2 runtime mod.
    /// </summary>
    public class DoorAssetHandler : DecoAssetHandler
    {
        public override void DrawDetailsSection(Asset selectedAsset)
        {
            selectedAsset.WallSettings = (int) WallBlock.Back;

            base.DrawDetailsSection(selectedAsset);
        }
    }
}
