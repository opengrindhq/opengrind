MOD = 10**9 + 7


def num_ways(steps, arr_len):
    def walk(pos, left):
        if left == 0:
            return 1 if pos == 0 else 0
        total = walk(pos, left - 1)
        if pos > 0:
            total += walk(pos - 1, left - 1)
        if pos + 1 < arr_len:
            total += walk(pos + 1, left - 1)
        return total

    return walk(0, steps) % MOD
