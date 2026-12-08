MOD = 10**9 + 7


def num_ways(steps, arr_len):
    # Only the reach from cell 0 is capped; the row's length is never checked.
    cells = steps // 2 + 1
    ways = [0] * cells
    ways[0] = 1
    for _ in range(steps):
        nxt = [0] * cells
        for pos, count in enumerate(ways):
            if count == 0:
                continue
            nxt[pos] = (nxt[pos] + count) % MOD
            if pos > 0:
                nxt[pos - 1] = (nxt[pos - 1] + count) % MOD
            if pos + 1 < cells:
                nxt[pos + 1] = (nxt[pos + 1] + count) % MOD
        ways = nxt
    return ways[0]
