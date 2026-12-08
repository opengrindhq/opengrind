def largest_perimeter(nums: list[int]) -> int:
    nums.sort()
    running_sum = 0
    ans = -1
    for x in nums:
        if running_sum >= x:  # Bug: >= instead of >
            ans = running_sum + x
        running_sum += x
    return ans
