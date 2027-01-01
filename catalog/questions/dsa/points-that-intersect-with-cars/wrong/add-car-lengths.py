def number_of_points(nums: list[list[int]]) -> int:
    total = 0
    for start, end in nums:
        length = end - start + 1
        total += length
    return total
