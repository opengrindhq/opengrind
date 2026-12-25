MOD = 10**9 + 7


def num_ways(steps, arr_len):
    cells = min(arr_len, steps // 2 + 1)
    ways = [0] * cells
    ways[0] = 1
    for _ in range(steps):
        # Changes the counts it is still reading, so a walk can move more than once in one step.
        for pos in range(cells):
            count = ways[pos]
            if pos > 0:
                ways[pos - 1] = (ways[pos - 1] + count) % MOD
            if pos + 1 < cells:
                ways[pos + 1] = (ways[pos + 1] + count) % MOD
    return ways[0]
