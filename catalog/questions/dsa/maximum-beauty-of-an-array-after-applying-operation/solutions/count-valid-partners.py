def maximum_beauty(nums: list[int], k: int) -> int:
    nums.sort()
    n = len(nums)
    best = 0
    span = 2 * k
    for left in range(n):
        # nums[left] is the smallest of its group. Count the values within the span above it.
        size = 0
        for right in range(left, n):
            gap = nums[right] - nums[left]
            if gap <= span:
                size += 1
            else:
                break
        if size > best:
            best = size
    return best
