from fractions import Fraction


def least_damage(power: int, damage: list[int], health: list[int]) -> int:
    attacks = [(h + power - 1) // power for h in health]  # health divided by power, rounded up
    # Fewest attacks for each point of damage first. Fraction compares the ratios exactly.
    order = sorted(range(len(damage)), key=lambda i: Fraction(attacks[i], damage[i]))
    elapsed = 0
    total = 0
    for i in order:
        elapsed += attacks[i]  # the second enemy i dies
        taken = damage[i] * elapsed  # it hit Bob in every second up to then
        total += taken
    return total
