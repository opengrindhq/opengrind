def distinct_averages(nums: list[int]) -> int:
    remaining = list(nums)
    averages = set()
    while remaining:
        low = min(remaining)
        high = max(remaining)
        remaining.remove(low)
        remaining.remove(high)
        averages.add((low + high) / 2)
    return len(averages)
