MOD = 1000000007


def count_non_crossing_matchings(n: int) -> int:
    m = n // 2
    ways = [1] + [0] * m
    for pairs in range(1, m + 1):
        total = 0
        for k in range(pairs):
            total += ways[k] * ways[pairs - 1 - k]
        ways[pairs] = total % MOD
    return ways[m]
