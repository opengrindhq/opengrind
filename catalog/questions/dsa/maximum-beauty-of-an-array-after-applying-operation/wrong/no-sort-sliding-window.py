def maximum_beauty(nums: list[int], k: int) -> int:
    # Mistake: forgetting to sort nums
    left = 0
    max_beauty = 0
    max_diff = 2 * k

    for right in range(len(nums)):
        while nums[right] - nums[left] > max_diff:
            left += 1
        window_size = right - left + 1
        if window_size > max_beauty:
            max_beauty = window_size

    return max_beauty
