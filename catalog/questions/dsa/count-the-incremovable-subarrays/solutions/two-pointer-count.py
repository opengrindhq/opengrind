def incremovable_subarray_count(nums: list[int]) -> int:
    n = len(nums)
    # Keeping nums[:i] and nums[j + 1:] works when both are strictly increasing and the two ends fit together.
    left = 0
    while left + 1 < n and nums[left] < nums[left + 1]:
        left += 1
    if left == n - 1:
        return n * (n + 1) // 2
    right = n - 1
    while right - 1 >= 0 and nums[right - 1] < nums[right]:
        right -= 1
    total = 0
    j = 0
    for i in range(0, left + 2):
        # The removed part is nums[i..j]. As i grows, the first valid j never moves left.
        j = max(j, i, right - 1)
        while j < n - 1 and i > 0 and not nums[i - 1] < nums[j + 1]:
            j += 1
        total += n - j
    return total
