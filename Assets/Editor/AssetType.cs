namespace ParkitectAssetEditor
{
    /// <summary>
    /// Asset types for <see cref="Asset"/>.
    /// </summary>
    public enum AssetType
    {
        Deco = 0,
        Wall = 1,
        Trashbin = 2,
        Bench = 3,
        Fence = 4,
        Lamp = 5,
        Sign = 6,
        Tv = 7,
        FlatRide = 8,
        ImageSign = 9,
        Train = 10,
        // Extended types handled in-game by the EssentialLoader2 runtime mod, which
        // dispatches on these integer values (Shop=11, Door=12, Path=13).
        Shop = 11,
        Door = 12,
        Path = 13,
        Generic = 14,
        ParticleEffect = 10001,
        Custom = 10002
    }
}
