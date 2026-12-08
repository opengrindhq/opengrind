def two_sum(nums: list[int], target: int) -> list[int]:
    # Wrong on purpose: sorts the values and returns positions in the sorted list.
    values = sorted(nums)
    lo, hi = 0, len(values) - 1
    while lo < hi:
        total = values[lo] + values[hi]
        if total == target:
            return [lo, hi]
        if total < target:
            lo += 1
        else:
            hi -= 1
    return []
