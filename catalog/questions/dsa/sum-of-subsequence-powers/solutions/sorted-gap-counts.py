from bisect import bisect_right


def sum_of_powers(nums, k):
    MOD = 10**9 + 7
    a = sorted(nums)
    n = len(a)
    gaps = sorted({a[j] - a[i] for i in range(n) for j in range(i + 1, n) if a[j] > a[i]})
    total = 0
    prev_gap = 0
    for t in gaps:
        # The values that can come just before j are the ones at most a[j] - t, a prefix of the sorted list.
        lim = [bisect_right(a, a[j] - t) - 1 for j in range(n)]
        ways = [1] * n
        for _ in range(k - 1):
            pref = [0] * (n + 1)
            for i in range(n):
                pref[i + 1] = pref[i] + ways[i]
            ways = [pref[lim[j] + 1] if lim[j] >= 0 else 0 for j in range(n)]
        count = sum(ways) % MOD
        total = (total + (t - prev_gap) * count) % MOD
        prev_gap = t
    return total % MOD
