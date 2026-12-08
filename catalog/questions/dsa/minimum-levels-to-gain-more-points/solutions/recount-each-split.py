def minimum_levels(possible):
    n = len(possible)
    for alice_levels in range(1, n):
        alice = sum(1 if x else -1 for x in possible[:alice_levels])
        bob = sum(1 if x else -1 for x in possible[alice_levels:])
        if alice > bob:
            return alice_levels
    return -1
