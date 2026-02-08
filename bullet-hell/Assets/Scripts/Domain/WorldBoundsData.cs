namespace Game.Domain.World
{
    /// <summary>
    /// Pure data definition of rectangular world bounds on the XZ plane.
    /// </summary>
    public struct WorldBoundsData
    {
        public float MinX;
        public float MaxX;
        public float MinZ;
        public float MaxZ;

        public WorldBoundsData(float minX, float maxX, float minZ, float maxZ)
        {
            MinX = minX;
            MaxX = maxX;
            MinZ = minZ;
            MaxZ = maxZ;
        }

        public static WorldBoundsData FromCenterSize(float centerX, float centerZ, float sizeX, float sizeZ)
        {
            var halfX = sizeX * 0.5f;
            var halfZ = sizeZ * 0.5f;
            return new WorldBoundsData(centerX - halfX, centerX + halfX, centerZ - halfZ, centerZ + halfZ);
        }
    }
}
