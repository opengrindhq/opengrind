from itertools import permutations


def least_damage(power: int, damage: list[int], health: list[int]) -> int:
    n = len(damage)
    attacks = [(h + power - 1) // power for h in health]  # health divided by power, rounded up
    best = None
    for order in permutations(range(n)):
        dies = [0] * n  # the second each enemy dies
        elapsed = 0
        total = 0
        for i in order:
            elapsed += attacks[i]
            dies[i] = elapsed
            total += damage[i] * dies[i]
        if best is None or total < best:
            best = total
    return best
