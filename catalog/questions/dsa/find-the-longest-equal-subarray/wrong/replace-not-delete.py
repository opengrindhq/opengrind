def longest_equal_subarray(nums: list[int], k: int) -> int:
    # Slip: the classic replacement window, with its length reported as the answer.
    counts = {}
    left = 0
    best = 0
    most = 0
    for right, value in enumerate(nums):
        counts[value] = counts.get(value, 0) + 1
        most = max(most, counts[value])
        while (right - left + 1) - most > k:
            counts[nums[left]] -= 1
            left += 1
        best = max(best, right - left + 1)
    return best
