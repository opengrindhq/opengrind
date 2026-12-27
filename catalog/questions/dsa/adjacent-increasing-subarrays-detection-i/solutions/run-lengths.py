def has_increasing_subarrays(nums: list[int], k: int) -> bool:
    n = len(nums)
    stretch = [1] * n  # how many values the rising stretch ending at each index holds
    for i in range(1, n):
        if nums[i] > nums[i - 1]:
            stretch[i] = stretch[i - 1] + 1
    for a in range(n - 2 * k + 1):
        first = stretch[a + k - 1]
        second = stretch[a + 2 * k - 1]
        if first >= k and second >= k:
            return True
    return False
