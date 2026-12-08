def num_ways(s):
    MOD = 10**9 + 7
    n = len(s)
    ones = [i for i, ch in enumerate(s) if ch == "1"]
    k = len(ones)
    if k % 3 != 0:
        return 0
    if k == 0:
        # Any two cut points among the n - 1 gaps work, so choose two of them.
        return (n - 1) * (n - 2) // 2 % MOD
    share = k // 3
    # The first cut moves across the zeros between the share's last one and the next one.
    first = ones[share] - ones[share - 1]
    # The second cut moves across the zeros between the second share's last one and the next one.
    second = ones[2 * share] - ones[2 * share - 1]
    return first * second % MOD
