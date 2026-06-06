using UnityEditor;
using UnityEngine;

namespace ParkitectAssetEditor.UI.AssetHandlers
{
    /// <summary>
    /// Handles custom paths. Loaded in-game by the EssentialLoader2 runtime mod.
    /// </summary>
    public class PathAssetHandler : IAssetTypeHandler
    {
        public void DrawDetailsSection(Asset selectedAsset)
        {
            selectedAsset.PathType = (Asset.PathTypes) EditorGUILayout.Popup("Path Type: ", (int) selectedAsset.PathType, new[]
            {
                Asset.PathTypes.Employee.ToString(),
                Asset.PathTypes.Normal.ToString(),
                Asset.PathTypes.Queue.ToString()
            });

            EditorGUILayout.LabelField("Material:", EditorStyles.boldLabel);
            selectedAsset.PathMaterialType = (Asset.PathMaterial) EditorGUILayout.Popup("Path Material Type: ", (int) selectedAsset.PathMaterialType, new[]
            {
                Asset.PathMaterial.Tiled.ToString(),
                Asset.PathMaterial.Sheet.ToString()
            });

            switch (selectedAsset.PathMaterialType)
            {
                case Asset.PathMaterial.Tiled:
                case Asset.PathMaterial.Sheet:
                    selectedAsset.PathSheet = EditorGUILayout.ObjectField("Texture: ", selectedAsset.PathSheet, typeof(Texture2D), false) as Texture2D;
                    selectedAsset.PathMask = EditorGUILayout.ObjectField("Mask: ", selectedAsset.PathMask, typeof(Texture2D), false) as Texture2D;
                    selectedAsset.PathNormal = EditorGUILayout.ObjectField("Normals: ", selectedAsset.PathNormal, typeof(Texture2D), false) as Texture2D;
                    break;
            }
        }
    }
}
