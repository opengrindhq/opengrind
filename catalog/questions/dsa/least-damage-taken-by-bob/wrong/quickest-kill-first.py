def least_damage(power: int, damage: list[int], health: list[int]) -> int:
    # Wrong on purpose: always defeat the enemy that needs the fewest attacks first.
    attacks = [(h + power - 1) // power for h in health]
    order = sorted(range(len(damage)), key=lambda i: attacks[i])
    elapsed = 0
    total = 0
    for i in order:
        elapsed += attacks[i]
        total += damage[i] * elapsed
    return total
