def largest_perimeter(nums: list[int]) -> int:
    nums.sort()
    best = -1
    for i in range(2, len(nums)):
        s = sum(nums[:i])
        if s > nums[i]:
            best = s + nums[i]
    return best
