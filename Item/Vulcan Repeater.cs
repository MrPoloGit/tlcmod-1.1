public bool PreShoot(Player player, Vector2 shootPos, Vector2 shootVel, int projType, int damage, float knockback, int owner)
{
    // The repeater always fires Vulcan Bolts.
    Projectile.NewProjectile(shootPos.X, shootPos.Y, shootVel.X, shootVel.Y, Config.projDefs.byName["Vulcan Bolt"].type, damage, knockback, owner);
    return false;
}
