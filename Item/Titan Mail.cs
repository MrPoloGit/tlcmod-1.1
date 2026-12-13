public void Effects(Player player) {
    player.rangedDamage += 0.05f;
    player.rangedCrit += 10;
}

public void SetBonus(Player player) {
	player.setBonus = "40% chance to not consume ammo";
    // Approximate: ammoCost80 and ammoCost75 together give about 40% ammo save.
    player.ammoCost80 = true;
    player.ammoCost75 = true;
    player.ShadowAura = true;
}