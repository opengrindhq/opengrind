def maximum_score(nums: list[int], k: int) -> int:
    # Wrong on purpose: widens to the left for as long as it can, then to the right.
    n = len(nums)
    left = right = k
    low = nums[k]
    best = low
    while left > 0 or right < n - 1:
        if left > 0:
            left -= 1
            low = min(low, nums[left])
        else:
            right += 1
            low = min(low, nums[right])
        best = max(best, low * (right - left + 1))
    return best
