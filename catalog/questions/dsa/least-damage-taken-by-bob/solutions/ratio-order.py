from fractions import Fraction


def least_damage(power: int, damage: list[int], health: list[int]) -> int:
    attacks = [(h + power - 1) // power for h in health]
    order = sorted(range(len(damage)), key=lambda i: Fraction(attacks[i], damage[i]))
    elapsed = 0
    total = 0
    for i in order:
        elapsed += attacks[i]
        total += damage[i] * elapsed
    return total
