def has_increasing_subarrays(nums: list[int], k: int) -> bool:
    # Wrong on purpose: the start index stops one short of n - 2k.
    n = len(nums)
    stretch = [1] * n
    for i in range(1, n):
        if nums[i] > nums[i - 1]:
            stretch[i] = stretch[i - 1] + 1
    for a in range(n - 2 * k):
        first = stretch[a + k - 1]
        second = stretch[a + 2 * k - 1]
        if first >= k and second >= k:
            return True
    return False
