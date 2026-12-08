def max_partition_value(nums: list[int], k: int) -> int:
    n = len(nums)
    NEG = -10**18
    prev = [NEG] * (n + 1)
    prev[0] = 0
    for i in range(1, k + 1):
        cur = [NEG] * (n + 1)
        for j in range(i, n + 1):
            lo = hi = nums[j - 1]
            total = 0
            best = NEG
            for p in range(j - 1, i - 2, -1):
                x = nums[p]
                total += x
                lo = min(lo, x)
                hi = max(hi, x)
                if prev[p] != NEG:
                    best = max(best, prev[p] + total - lo + hi)
            cur[j] = best
        prev = cur
    return prev[n]
