def max_median_sum(nums: list[int]) -> int:
    waiting = list(nums)
    total = 0
    for _ in range(len(nums) // 3):
        large = max(waiting)  # can never be a median, so it is spent as the partner
        waiting.remove(large)
        median = max(waiting)  # the best median still possible
        waiting.remove(median)
        small = min(waiting)  # the cheapest number to lose
        waiting.remove(small)
        total += median
    return total
