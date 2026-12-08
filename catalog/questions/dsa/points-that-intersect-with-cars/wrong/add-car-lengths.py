def number_of_points(nums: list[list[int]]) -> int:
    total = 0
    for start, end in nums:
        total += end - start + 1
    return total
