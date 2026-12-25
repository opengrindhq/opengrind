MOD = 10**9 + 7


def num_ways(steps, arr_len):
    ways = [0] * arr_len
    ways[0] = 1
    for left in range(steps - 1, -1, -1):  # the steps still to make after this one
        before = ways
        ways = [0] * arr_len
        for pos, count in enumerate(before):
            if count == 0:
                continue
            ways[pos] = (ways[pos] + count) % MOD
            if pos > 0:
                ways[pos - 1] = (ways[pos - 1] + count) % MOD
            if pos + 1 < arr_len:
                ways[pos + 1] = (ways[pos + 1] + count) % MOD
    answer = ways[0]
    return answer
