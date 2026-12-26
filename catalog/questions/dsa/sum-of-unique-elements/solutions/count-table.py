def sum_of_unique(nums: list[int]) -> int:
    counts = {}
    for value in nums:
        count = counts.get(value, 0) + 1
        counts[value] = count
    total = 0
    for value, count in counts.items():
        if count == 1:
            total += value
    return total
