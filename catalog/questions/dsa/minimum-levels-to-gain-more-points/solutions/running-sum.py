def minimum_levels(possible):
    points = [1 if x else -1 for x in possible]
    total = sum(points)
    alice = 0
    # Alice plays at most n - 1 levels, so Bob always has one left. Bob's score is total - alice.
    for played, p in enumerate(points[:-1], 1):
        alice += p
        if 2 * alice > total:
            return played
    return -1
