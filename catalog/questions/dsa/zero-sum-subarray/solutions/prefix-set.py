def has_zero_sum_subarray(nums: list[int]) -> bool:
    seen = {0}
    total = 0
    for x in nums:
        total += x
        if total in seen:
            return True
        seen.add(total)
    return False
