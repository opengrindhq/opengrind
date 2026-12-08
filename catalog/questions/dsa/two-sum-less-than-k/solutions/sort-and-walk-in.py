def two_sum_less_than_k(nums: list[int], k: int) -> int:
    values = sorted(nums)
    lo, hi = 0, len(values) - 1
    best = -1
    while lo < hi:
        total = values[lo] + values[hi]
        if total < k:
            best = max(best, total)
            lo += 1
        else:
            hi -= 1
    return best
