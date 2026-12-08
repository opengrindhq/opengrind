from math import comb


def count_non_crossing_matchings(n: int) -> int:
    # Wrong on purpose: reduce the binomial modulo the prime first, then divide.
    m = n // 2
    return (comb(n, m) % 1000000007) // (m + 1)
