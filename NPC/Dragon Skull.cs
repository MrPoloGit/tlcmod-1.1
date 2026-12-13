public static bool SpawnNPC(int x, int y, int playerID)
{
    return Main.player[playerID].zoneDungeon && Main.rand.Next(18) == 0;
}

// Need death dust