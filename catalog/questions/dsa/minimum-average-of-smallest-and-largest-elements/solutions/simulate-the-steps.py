def minimum_average(nums: list[int]) -> float:
    remaining = list(nums)
    averages = []
    while remaining:
        low = min(remaining)
        high = max(remaining)
        remaining.remove(low)
        remaining.remove(high)
        averages.append((low + high) / 2)
    return min(averages)
