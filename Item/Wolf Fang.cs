public void UseItem(Player player, int playerID)
{
    player.AddBuff("Werewolf Pet Buff", 18000, false);
    int type = Config.projDefs.byName["Werewolf Pet"].type;
    foreach (Projectile p in Main.projectile)
        if (p.active && p.owner == playerID && p.type == type) return;
    Projectile.NewProjectile(player.position.X, player.position.Y, 0f, 0f, type, 0, 0f, playerID);
}
