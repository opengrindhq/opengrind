MOD = 10**9 + 7


def num_ways(steps, arr_len):
    ways = [0] * arr_len
    ways[0] = 1
    for _ in range(steps):
        nxt = [0] * arr_len
        for pos, count in enumerate(ways):
            if count == 0:
                continue
            nxt[pos] = (nxt[pos] + count) % MOD
            if pos > 0:
                nxt[pos - 1] = (nxt[pos - 1] + count) % MOD
            if pos + 1 < arr_len:
                nxt[pos + 1] = (nxt[pos + 1] + count) % MOD
        ways = nxt
    return ways[0]
