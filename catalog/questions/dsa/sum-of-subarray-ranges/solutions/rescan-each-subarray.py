def sub_array_ranges(nums):
    n = len(nums)
    total = 0
    for start in range(n):
        for end in range(start, n):
            piece = nums[start:end + 1]
            gap = max(piece) - min(piece)
            total += gap
    return total
