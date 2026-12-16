def climb_stairs(n):
    before, ways = 1, 1  # routes to the ground, and to the first step
    for step in range(2, n + 1):
        total = ways + before  # a single step from one below, or a double step from two below
        before = ways
        ways = total
    return ways
