from math import comb


def count_great_arrays(n: int, m: int, k: int) -> int:
    mod = 1_000_000_007
    size = m + 1

    def binom(a: int, b: int) -> int:
        return comb(a, b) if 0 <= b <= a else 0

    # ways[r]: good arrays so far that end at a value with r set bits.
    ways = [1] * size
    for _ in range(n - 1):
        ways = [
            sum(ways[q] * binom(r, k) * binom(m - r, q - k) for q in range(size)) % mod
            for r in range(size)
        ]
    return sum(binom(m, p) * ways[p] for p in range(size)) % mod
