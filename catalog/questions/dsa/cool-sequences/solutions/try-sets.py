from itertools import combinations
from math import gcd


def cool_sequence(n: int) -> list[int]:
    if n <= 2:
        return [-1]
    # 1 shares nothing with any sum, so start from 2.
    for picks in combinations(range(2, 60001), n):
        total = sum(picks)
        shares = [gcd(a, total) for a in picks]
        common = gcd(*picks)
        if common == 1 and 1 not in shares:
            return list(picks)
    return [-1]
