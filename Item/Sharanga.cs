public bool PreShoot(Player player, Vector2 shootPos, Vector2 shootVel, int projType, int damage, float knockback, int owner)
{
    // Any arrow used as ammo fires a Spectral Arrow instead.
    Projectile.NewProjectile(shootPos.X, shootPos.Y, shootVel.X, shootVel.Y, Config.projDefs.byName["Spectral Arrow"].type, damage, knockback, owner);
    return false;
}
