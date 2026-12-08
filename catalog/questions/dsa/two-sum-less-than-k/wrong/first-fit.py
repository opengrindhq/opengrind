def two_sum_less_than_k(nums: list[int], k: int) -> int:
    # Wrong on purpose: returns the first total below the limit instead of the largest.
    values = sorted(nums)
    lo, hi = 0, len(values) - 1
    while lo < hi:
        total = values[lo] + values[hi]
        if total < k:
            return total
        hi -= 1
    return -1
