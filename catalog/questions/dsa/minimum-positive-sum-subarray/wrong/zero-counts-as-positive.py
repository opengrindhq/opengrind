def minimum_sum_subarray(nums: list[int], l: int, r: int) -> int:
    # Wrong on purpose: a sum of exactly 0 counts as positive.
    total = [0]
    for x in nums:
        total.append(total[-1] + x)
    n = len(nums)
    best = -1
    for start in range(n):
        for length in range(l, min(r, n - start) + 1):
            s = total[start + length] - total[start]
            if s >= 0 and (best == -1 or s < best):
                best = s
    return best
