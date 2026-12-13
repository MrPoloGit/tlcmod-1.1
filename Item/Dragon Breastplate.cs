public void Effects(Player player) {
    player.meleeCrit += 5;
    player.meleeDamage += 0.05f;
}

public void SetBonus(Player player) {
	player.setBonus = "21% increased melee and movement speed";
	player.meleeSpeed += 0.21f;
    player.moveSpeed += 0.21f;
    player.ShadowTail = true;
}