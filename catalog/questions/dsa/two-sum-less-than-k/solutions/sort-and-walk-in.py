def two_sum_less_than_k(nums: list[int], k: int) -> int:
    values = sorted(nums)
    lo, hi = 0, len(values) - 1
    best = -1
    while lo < hi:
        small, large = values[lo], values[hi]
        total = small + large
        if total < k:
            # large is the biggest partner left, so small can do no better.
            best = max(best, total)
            lo += 1
        else:
            # small is the smallest partner left, so large is too big for every number left.
            hi -= 1
    return best
