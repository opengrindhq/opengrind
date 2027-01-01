from itertools import permutations

MOD = 10**9 + 7


def count_lineups(n, k):
    total = 0
    for lineup in permutations(range(1, n + 1)):
        tallest = 0
        seen_at = []  # the places of the sticks that are seen
        for place, stick in enumerate(lineup):
            if stick > tallest:
                tallest = stick
                seen_at.append(place)
        seen = len(seen_at)
        if seen == k:
            total += 1
    return total % MOD
