def max_frequency(nums: list[int], k: int) -> int:
    values = sorted(nums)
    left = 0
    total = 0
    best = 0
    for right, value in enumerate(values):
        total += value
        # Cost of raising every value in the window up to the largest one, which is `value`.
        while value * (right - left + 1) - total > k:
            total -= values[left]
            left += 1
        best = max(best, right - left + 1)
    return best
