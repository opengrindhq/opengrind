def minimum_levels(possible):
    n = len(possible)
    total = 0
    for x in possible:
        total += 1 if x else -1
    alice = 0
    # Alice plays at most n - 1 levels, so Bob always has one left.
    for played in range(1, n):
        point = 1 if possible[played - 1] else -1
        alice += point
        # The two scores always add up to total.
        bob = total - alice
        if alice > bob:
            return played
    return -1
