def maximum_score(nums: list[int], k: int) -> int:
    n = len(nums)
    left = right = k
    low = nums[k]
    best = low
    while left > 0 or right < n - 1:
        # A missing neighbour counts as smaller than any value, so the other side is taken.
        left_value = nums[left - 1] if left > 0 else -1
        right_value = nums[right + 1] if right < n - 1 else -1
        if left_value >= right_value:
            left -= 1
            low = min(low, nums[left])
        else:
            right += 1
            low = min(low, nums[right])
        width = right - left + 1
        score = low * width
        best = max(best, score)
    return best
