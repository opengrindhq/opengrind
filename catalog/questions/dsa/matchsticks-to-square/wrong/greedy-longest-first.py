def makesquare(matchsticks: list[int]) -> bool:
    # Wrong on purpose: each stick goes on the currently shortest side, and that choice is never revisited.
    total = sum(matchsticks)
    if total % 4:
        return False
    side = total // 4
    sides = [0, 0, 0, 0]
    sticks = sorted(matchsticks, reverse=True)
    for length in sticks:
        k = min(range(4), key=lambda j: sides[j])
        before = sides[k]
        sides[k] = before + length
    return all(s == side for s in sides)
