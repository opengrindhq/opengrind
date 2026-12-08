def has_zero_sum_subarray(nums: list[int]) -> bool:
    # Wrong on purpose: the set of running totals starts empty, so a run from the first number is missed.
    seen = set()
    total = 0
    for x in nums:
        total += x
        if total in seen:
            return True
        seen.add(total)
    return False
