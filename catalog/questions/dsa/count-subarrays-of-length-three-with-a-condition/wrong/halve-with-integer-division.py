def count_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: halves the middle value with integer division, so an odd middle value is rounded down.
    count = 0
    for i in range(len(nums) - 2):
        if nums[i] + nums[i + 2] == nums[i + 1] // 2:
            count += 1
    return count
