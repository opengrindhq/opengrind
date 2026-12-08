MOD = 10**9 + 7


def count_lineups(n, k):
    # ways[seen]: lineups of the sticks so far in which `seen` sticks are seen
    ways = [1]  # no sticks: one empty lineup, nothing seen
    for size in range(1, n + 1):
        new = [0] * (size + 1)
        for seen in range(1, size + 1):
            # The shortest stick stands first (it is seen) or behind one of the size - 1 others (no change).
            behind = ways[seen] * (size - 1) if seen < len(ways) else 0
            new[seen] = (ways[seen - 1] + behind) % MOD
        ways = new
    return ways[k]
