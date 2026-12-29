def min_absolute_difference(nums: list[int], x: int) -> int:
    gap = max(x, 1)  # a position never pairs with itself
    best = float("inf")
    n = len(nums)
    for i in range(n):
        first = i + gap  # the first position far enough after i
        for j in range(first, n):
            best = min(best, abs(nums[i] - nums[j]))
    return best
