MOD = 10**9 + 7


def count_lineups(n, k):
    # ways[seen]: lineups of the sticks so far in which `seen` sticks are seen
    ways = [1]  # no sticks: one empty lineup, nothing seen
    for size in range(1, n + 1):
        places = size - 1  # places behind another stick for the new, shortest one
        new = [0] * (size + 1)
        for seen in range(1, size + 1):
            first = ways[seen - 1]  # the new stick stands first, so one more is seen
            same = ways[seen] if seen < len(ways) else 0
            behind = same * places  # it stands behind another stick, so nothing changes
            new[seen] = (first + behind) % MOD
        ways = new
    return ways[k]
