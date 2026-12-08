import sys

MOD = 10**9 + 7


def count_derangements(n: int) -> int:
    sys.setrecursionlimit(10000)

    def derangements(k: int) -> int:
        if k == 0:
            return 1
        if k == 1:
            return 0
        # Item k goes to one of k - 1 places; the displaced item either fills k's place or not.
        return (k - 1) * (derangements(k - 1) + derangements(k - 2)) % MOD

    return derangements(n)
