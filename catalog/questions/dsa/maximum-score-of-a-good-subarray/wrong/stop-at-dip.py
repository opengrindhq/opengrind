def maximum_score(nums: list[int], k: int) -> int:
    # Wrong on purpose: widens toward the larger neighbour, but stops at the first value below the smallest so far.
    n = len(nums)
    left = right = k
    low = nums[k]
    best = low
    while left > 0 or right < n - 1:
        left_value = nums[left - 1] if left > 0 else -1
        right_value = nums[right + 1] if right < n - 1 else -1
        if left_value >= right_value:
            if left_value < low:
                break
            left -= 1
            low = min(low, nums[left])
        else:
            if right_value < low:
                break
            right += 1
            low = min(low, nums[right])
        best = max(best, low * (right - left + 1))
    return best
