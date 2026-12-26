def maximum_beauty(nums: list[int], k: int) -> int:
    # Mistake: nums is never sorted, so nums[left] may not be the smallest
    left = 0
    best = 0
    span = 2 * k

    for right in range(len(nums)):
        while nums[right] - nums[left] > span:
            left += 1
        size = right - left + 1
        if size > best:
            best = size

    return best
