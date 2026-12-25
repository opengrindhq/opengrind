def largest_perimeter(nums: list[int]) -> int:
    # Wrong on purpose: a polygon can have more than three sides.
    nums.sort()
    n = len(nums)
    if nums[n - 3] + nums[n - 2] > nums[n - 1]:
        return nums[n - 3] + nums[n - 2] + nums[n - 1]
    return -1
