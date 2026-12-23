def max_frequency(nums: list[int], k: int) -> int:
    left = 0
    total = 0
    best = 0
    for right, target in enumerate(nums):
        total += target
        size = right - left + 1
        cost = target * size - total
        while cost > k:
            total -= nums[left]
            left += 1
            size -= 1
            cost = target * size - total
        best = max(best, size)
    return best
