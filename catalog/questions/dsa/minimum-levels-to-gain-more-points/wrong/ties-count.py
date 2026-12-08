def minimum_levels(possible):
    points = [1 if x else -1 for x in possible]
    total = sum(points)
    alice = 0
    for played, p in enumerate(points[:-1], 1):
        alice += p
        if 2 * alice >= total:
            return played
    return -1
