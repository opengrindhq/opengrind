def sub_array_ranges(nums):
    n = len(nums)
    total = 0
    for i in range(n):
        for j in range(i, n):
            piece = nums[i:j + 1]
            total += max(piece) - min(piece)
    return total
