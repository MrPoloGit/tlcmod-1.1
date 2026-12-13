public static bool SpawnNPC(int x, int y, int playerID)
{
    return Main.hardMode && Main.tile[x, y].active && (Main.tile[x, y].type == 22 || Main.tile[x, y].type == 23 || Main.tile[x, y].type == 25 || Main.tile[x, y].type == 112) && y >= Main.rockLayer && Main.rand.Next(80) == 0;
}

// Stock AI only (aiStyle 23). No attack code.
