def maximum_beauty(nums: list[int], k: int) -> int:
    nums.sort()
    left = 0
    best = 0

    for right in range(len(nums)):
        # Mistake: the largest gap allowed is 2 * k, not k
        while nums[right] - nums[left] > k:
            left += 1
        size = right - left + 1
        if size > best:
            best = size

    return best
