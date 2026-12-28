from bisect import bisect_right


def sum_of_powers(nums, k):
    MOD = 10**9 + 7
    a = sorted(nums)
    n = len(a)
    gaps = sorted({a[j] - a[i] for i in range(n) for j in range(i + 1, n) if a[j] > a[i]})
    total = 0
    prev_gap = 0
    for t in gaps:
        # Just before a[j] in a group comes a value of at most highest[j]. Those are a prefix of a, up to lim[j].
        highest = [value - t for value in a]
        lim = [bisect_right(a, highest[j]) - 1 for j in range(n)]
        ways = [1] * n
        for size in range(2, k + 1):
            shorter = ways
            pref = [0] * (n + 1)
            for i in range(n):
                pref[i + 1] = pref[i] + shorter[i]
            ways = [pref[lim[j] + 1] if lim[j] >= 0 else 0 for j in range(n)]
        count = sum(ways) % MOD
        rise = t - prev_gap
        added = rise * count
        total = (total + added) % MOD
        prev_gap = t
    return total % MOD
