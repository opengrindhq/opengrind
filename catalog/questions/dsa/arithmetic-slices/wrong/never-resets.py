def number_of_arithmetic_slices(nums: list[int]) -> int:
    # Wrong on purpose: the running count is never reset when the gap changes.
    total = 0
    run = 0
    for i in range(2, len(nums)):
        if nums[i] - nums[i - 1] == nums[i - 1] - nums[i - 2]:
            run += 1
        total += run
    return total
