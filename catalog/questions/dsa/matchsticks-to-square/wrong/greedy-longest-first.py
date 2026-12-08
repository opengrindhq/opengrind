def makesquare(matchsticks: list[int]) -> bool:
    # Wrong on purpose: each stick goes on the currently shortest side, and that choice is never revisited.
    total = sum(matchsticks)
    if total % 4:
        return False
    side = total // 4
    sides = [0, 0, 0, 0]
    for length in sorted(matchsticks, reverse=True):
        k = min(range(4), key=lambda j: sides[j])
        sides[k] += length
    return all(s == side for s in sides)
