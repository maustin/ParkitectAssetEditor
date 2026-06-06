using UnityEditor;
using UnityEngine;

namespace ParkitectAssetEditor.UI.AssetHandlers
{
    /// <summary>
    /// Handles custom shops (food stalls etc.) and their products.
    /// Loaded in-game by the EssentialLoader2 runtime mod.
    /// </summary>
    public class ShopAssetHandler : IAssetTypeHandler
    {
        private ShopProduct _selectedProduct;
        private Vector2 _productScrollPosition;

        public void DrawDetailsSection(Asset selectedAsset)
        {
            Event e = Event.current;

            selectedAsset.Walkable = (Asset.WalkableFlag) EditorGUILayout.Popup("Walkable: ", (int) selectedAsset.Walkable, new[]
            {
                Asset.WalkableFlag.NOT_WALKABLE.ToString(),
                Asset.WalkableFlag.WALKABLE.ToString(),
                Asset.WalkableFlag.DIRECTIONAL.ToString(),
                Asset.WalkableFlag.FORWARD.ToString()
            });

            GUILayout.Space(10);
            EditorGUILayout.LabelField("Products:", EditorStyles.boldLabel);
            _productScrollPosition =
                EditorGUILayout.BeginScrollView(_productScrollPosition, "GroupBox", GUILayout.Height(100));
            foreach (var product in selectedAsset.Products)
            {
                Color gui = GUI.color;
                if (product == _selectedProduct)
                {
                    GUI.color = Color.red;
                }

                if (GUILayout.Button(product.Name + "    $" + product.Price + " (" + product.ProductType + ")"))
                {
                    GUI.FocusControl("");
                    if (e.button == 1)
                    {
                        selectedAsset.Products.Remove(product);
                        GUI.color = gui;
                        break;
                    }

                    if (_selectedProduct == product)
                    {
                        _selectedProduct = null;
                        GUI.color = gui;
                        break;
                    }

                    _selectedProduct = product;
                }

                GUI.color = gui;
            }

            EditorGUILayout.EndScrollView();

            if (GUILayout.Button("Add Product"))
            {
                selectedAsset.Products.Add(new ShopProduct());
            }

            if (_selectedProduct != null)
            {
                if (!selectedAsset.Products.Contains(_selectedProduct))
                {
                    _selectedProduct = null;
                    return;
                }

                GUILayout.Space(10);
                _selectedProduct.ShopProductSection();
            }
        }
    }
}
