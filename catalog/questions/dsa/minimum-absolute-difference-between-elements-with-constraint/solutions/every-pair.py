def min_absolute_difference(nums: list[int], x: int) -> int:
    gap = max(x, 1)  # a position never pairs with itself
    best = float("inf")
    n = len(nums)
    for i in range(n):
        for j in range(i + gap, n):
            best = min(best, abs(nums[i] - nums[j]))
    return best
