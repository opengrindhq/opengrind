def max_adjacent_distance(nums: list[int]) -> int:
    line = nums + [nums[0]]  # the first number again, so the last one has a next
    best = 0
    for i in range(len(nums)):
        gap = abs(line[i] - line[i + 1])
        best = max(best, gap)
    return best
