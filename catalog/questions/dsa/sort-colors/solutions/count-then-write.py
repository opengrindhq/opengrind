def sort_colors(nums):
    counts = [0, 0, 0]
    for value in nums:
        counts[value] += 1
    k = 0
    for value in range(3):
        for _ in range(counts[value]):
            nums[k] = value
            k += 1
