def incremovable_subarray_count(nums: list[int]) -> int:
    # Wrong on purpose: treats equal neighbours as increasing.
    n = len(nums)
    left = 0
    while left + 1 < n and nums[left] <= nums[left + 1]:
        left += 1
    if left == n - 1:
        return n * (n + 1) // 2
    right = n - 1
    while right - 1 >= 0 and nums[right - 1] <= nums[right]:
        right -= 1
    total = 0
    j = 0
    for i in range(0, left + 2):
        j = max(j, i, right - 1)
        while j < n - 1 and i > 0 and not nums[i - 1] <= nums[j + 1]:
            j += 1
        total += n - j
    return total
