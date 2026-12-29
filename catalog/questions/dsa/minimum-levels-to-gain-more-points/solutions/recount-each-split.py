def minimum_levels(possible):
    n = len(possible)
    for played in range(1, n):
        # Alice plays levels 0 to played - 1.
        alice = 0
        for i in range(played):
            alice += 1 if possible[i] else -1
        # Bob plays the rest.
        bob = 0
        for j in range(played, n):
            bob += 1 if possible[j] else -1
        if alice > bob:
            return played
    return -1
