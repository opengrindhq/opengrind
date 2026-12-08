MOD = 10**9 + 7


def count_lineups(n, k):
    # Wrong on purpose: the shortest stick gets one place fewer behind the others.
    ways = [1]
    for size in range(1, n + 1):
        new = [0] * (size + 1)
        for seen in range(0, size + 1):
            behind = ways[seen] * (size - 2) if seen < len(ways) else 0
            new[seen] = (ways[seen - 1] if seen >= 1 else 0) + behind
            new[seen] %= MOD
        ways = new
    return ways[k]
