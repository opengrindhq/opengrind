def has_zero_sum_subarray(nums: list[int]) -> bool:
    seen = {0}  # the total before any number
    total = 0
    for x in nums:
        total += x
        if total in seen:
            return True  # the numbers since then add up to 0
        seen.add(total)
    return False
