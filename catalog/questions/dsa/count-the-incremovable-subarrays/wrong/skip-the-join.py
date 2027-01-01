def incremovable_subarray_count(nums: list[int]) -> int:
    # Wrong on purpose: checks that the kept front and the kept back each rise, but not that they fit together.
    n = len(nums)
    left = 0
    while left + 1 < n and nums[left] < nums[left + 1]:
        left += 1
    if left == n - 1:
        return n * (n + 1) // 2
    right = n - 1
    while right - 1 >= 0 and nums[right - 1] < nums[right]:
        right -= 1
    total = 0
    for i in range(left + 2):
        total += n - max(i, right - 1)
    return total
