def max_distance(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    for left in range(n):
        last = left  # the farthest position so far that holds the same value
        for right in range(left + 1, n):
            if nums[right] == nums[left]:
                last = right
        gap = last - left
        best = max(best, gap)
    return best
