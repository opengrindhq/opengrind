def num_ways(s):
    # Wrong on purpose: a string with no ones is treated as having no way to split.
    MOD = 10**9 + 7
    ones = [i for i, ch in enumerate(s) if ch == "1"]
    k = len(ones)
    if k == 0 or k % 3 != 0:
        return 0
    share = k // 3
    return (ones[share] - ones[share - 1]) * (ones[2 * share] - ones[2 * share - 1]) % MOD
