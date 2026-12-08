def sum_of_unique(nums: list[int]) -> int:
    counts = {}
    for value in nums:
        counts[value] = counts.get(value, 0) + 1
    return sum(value for value, count in counts.items() if count == 1)
