def largest_perimeter(nums: list[int]) -> int:
    nums = sorted(nums)
    # Test each group from the largest side down; the first group that passes has the largest sum.
    for i in range(len(nums) - 1, 1, -1):
        if nums[i - 2] + nums[i - 1] > nums[i]:
            return nums[i - 2] + nums[i - 1] + nums[i]
    return 0
