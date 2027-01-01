def incremovable_subarray_count(nums: list[int]) -> int:
    n = len(nums)
    # Keeping nums[:i] and nums[j + 1:] works when both are strictly increasing and the two ends fit together.
    left = 0
    while left + 1 < n and nums[left] < nums[left + 1]:
        left += 1
    if left == n - 1:
        return n * (n + 1) // 2
    last_start = left + 1  # starting later would keep a front that stops rising
    right = n - 1
    while right - 1 >= 0 and nums[right - 1] < nums[right]:
        right -= 1
    first_end = right - 1  # ending earlier would keep a back that doesn't rise
    total = 0
    j = first_end
    for i in range(last_start + 1):
        # The removed part is nums[i..j]. As i grows, the first valid j never moves left.
        j = max(j, i)
        if i > 0:
            last_kept = nums[i - 1]  # the front's last value must be below the back's first
            while j < n - 1 and last_kept >= nums[j + 1]:
                j += 1
        works = n - j
        total += works
    return total
