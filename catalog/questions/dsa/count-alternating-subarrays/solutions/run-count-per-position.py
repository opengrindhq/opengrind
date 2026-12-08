def count_alternating_subarrays(nums: list[int]) -> int:
    total = 0
    run = 0
    for i, value in enumerate(nums):
        if i > 0 and value != nums[i - 1]:
            run += 1
        else:
            run = 1
        total += run
    return total
