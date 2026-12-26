from itertools import permutations

MOD = 10**9 + 7


def count_derangements(n: int) -> int:
    # Items and places are both numbered from 0 here.
    total = 0
    for p in permutations(range(n)):
        if all(p[i] != i for i in range(n)):
            total += 1
    return total % MOD
