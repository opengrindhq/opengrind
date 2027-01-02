def max_sum(nums: list[int], k: int, m: int) -> int:
    n = len(nums)
    NEG = -10**18
    pre = [0] * (n + 1)
    for i, x in enumerate(nums):
        pre[i + 1] = pre[i] + x
    # Row i holds the best total of each count inside the first i elements. Only the last m + 1 rows are kept.
    w = m + 1
    rows = [None] * w
    rows[0] = [0] + [NEG] * k
    # best[j]: what the best start so far is worth to the j-th subarray.
    best = [NEG] * (k + 1)
    for i in range(1, n + 1):
        s = i - m
        row = rows[(i - 1) % w][:]
        for j in range(1, min(k, i // m) + 1):
            # Starting right after the first s elements has just become long enough.
            before = rows[s % w][j - 1]
            worth = before - pre[s]
            best[j] = max(best[j], worth)
            take = pre[i] + best[j]
            skip = row[j]
            row[j] = max(skip, take)
        rows[i % w] = row
    return rows[n % w][k]
