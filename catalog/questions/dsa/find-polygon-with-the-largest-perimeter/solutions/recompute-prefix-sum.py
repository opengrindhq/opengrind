def largest_perimeter(nums: list[int]) -> int:
    nums.sort()
    best = -1
    for i in range(2, len(nums)):
        shorter_sum = sum(nums[:i])
        if shorter_sum > nums[i]:
            best = shorter_sum + nums[i]
    return best
