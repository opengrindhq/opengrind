def climb_stairs(n):
    # Wrong on purpose: a staircase of two steps is given one route, as if the double step were not a move.
    if n <= 2:
        return 1
    before, ways = 1, 2
    for _ in range(n - 2):
        before, ways = ways, before + ways
    return ways
