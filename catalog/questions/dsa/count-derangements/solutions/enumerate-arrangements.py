from itertools import permutations

MOD = 10**9 + 7


def count_derangements(n: int) -> int:
    total = 0
    for p in permutations(range(n)):
        if all(p[i] != i for i in range(n)):
            total += 1
    return total % MOD
