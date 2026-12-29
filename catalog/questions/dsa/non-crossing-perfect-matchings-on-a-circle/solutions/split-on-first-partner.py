MOD = 1000000007


def count_non_crossing_matchings(n: int) -> int:
    m = n // 2
    ways = [1] + [0] * m  # no points: one way, tie nothing
    for pairs in range(1, m + 1):
        total = 0
        for k in range(pairs):
            inside = k  # ropes between point 0 and its partner, 2k + 1
            outside = pairs - 1 - k  # ropes on the other side
            product = ways[inside] * ways[outside]
            total += product
        ways[pairs] = total % MOD
    return ways[m]
