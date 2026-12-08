def max_frequency(nums: list[int], k: int) -> int:
    left = 0
    total = 0
    best = 0
    for right in range(len(nums)):
        total += nums[right]
        while nums[right] * (right - left + 1) - total > k:
            total -= nums[left]
            left += 1
        best = max(best, right - left + 1)
    return best
