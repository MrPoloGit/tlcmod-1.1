public static bool SpawnNPC(int x, int y, int playerID)
{
    return Main.hardMode && !Main.dayTime && Main.tile[x, y].active && (Main.tile[x, y].type == 109 || Main.tile[x, y].type == 116 || Main.tile[x, y].type == 117) && y < Main.rockLayer && Main.tile[x, y - 1].liquid == 0 && Main.rand.Next(4) == 0;
}

public void AI()
{
    npc.AI(true);
    npc.ai[3] += 1f;
    if (npc.ai[3] >= 180f)
    {
        npc.ai[3] = 0f;
        if (Main.netMode != 1 && Collision.CanHit(npc.position, npc.width, npc.height, Main.player[npc.target].position, Main.player[npc.target].width, Main.player[npc.target].height))
        {
            Player player = Main.player[npc.target];
            Vector2 center = new Vector2(npc.position.X + npc.width * 0.5f, npc.position.Y + npc.height * 0.5f);
            Vector2 velocity = new Vector2(player.position.X + player.width * 0.5f, player.position.Y + player.height * 0.5f) - center;
            if (velocity.Length() > 0f)
            {
                velocity.Normalize();
                velocity *= 7f;
                int i = Projectile.NewProjectile(center.X, center.Y, velocity.X, velocity.Y, 84, 25, 0f, Main.myPlayer);
                if (i >= 0) Main.projectile[i].timeLeft = 300;
                npc.netUpdate = true;
            }
        }
    }
}

