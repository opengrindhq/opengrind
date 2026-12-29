def min_health(damage: list[int], armor: int) -> int:
    best = sum(damage) + 1  # the start needed with no armor
    for spot in range(len(damage)):
        hit = damage[spot]
        saved = min(armor, hit)
        taken = damage[:]
        taken[spot] = hit - saved
        lost = sum(taken)
        needed = lost + 1
        best = min(best, needed)
    return best
