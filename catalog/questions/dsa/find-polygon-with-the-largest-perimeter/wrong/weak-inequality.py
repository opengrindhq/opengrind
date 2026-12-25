def largest_perimeter(nums: list[int]) -> int:
    nums.sort()
    running_sum = 0
    best = -1
    for x in nums:
        if running_sum >= x:  # Wrong on purpose: a match is flat, so it must be >.
            best = running_sum + x
        running_sum += x
    return best
