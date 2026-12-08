def max_sum(nums: list[int], k: int, m: int) -> int:
    n = len(nums)
    NEG = -10**18
    pre = [0] * (n + 1)
    for i, x in enumerate(nums):
        pre[i + 1] = pre[i] + x
    # Only m + 1 rows are kept: the row for `i` and the row for `i - m`, whose start becomes usable at `i`.
    w = m + 1
    rows = [None] * w
    rows[0] = [0] + [NEG] * k
    # best[j]: the largest (best j - 1 subarrays before a usable start s) - pre[s], over usable starts s.
    best = [NEG] * (k + 1)
    for i in range(1, n + 1):
        s = i - m
        if s >= 0:
            row_s = rows[s % w]
            for j in range(1, min(k, s // m + 1) + 1):
                best[j] = max(best[j], row_s[j - 1] - pre[s])
        row = rows[(i - 1) % w][:]
        for j in range(1, min(k, i // m) + 1):
            row[j] = max(row[j], pre[i] + best[j])
        rows[i % w] = row
    return rows[n % w][k]
