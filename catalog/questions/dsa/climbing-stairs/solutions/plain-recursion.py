def climb_stairs(n):
    if n <= 1:
        return 1  # the ground: stay put. The first step: one single step.
    ways = 0
    for move in (1, 2):  # the last move: a single step or a double step
        below = n - move
        routes = climb_stairs(below)
        total = ways + routes
        ways = total
    return ways
