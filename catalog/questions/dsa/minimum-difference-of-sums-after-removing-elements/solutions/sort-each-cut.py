def minimum_difference(nums: list[int]) -> int:
    n = len(nums) // 3
    best = float("inf")
    # A cut k puts nums[:k] on its left and nums[k:] on its right. Each side needs n values.
    for k in range(n, 2 * n + 1):
        small = sorted(nums[:k])[:n]
        large = sorted(nums[k:])[-n:]
        low = sum(small)
        high = sum(large)
        gap = low - high
        best = min(best, gap)
    return best
