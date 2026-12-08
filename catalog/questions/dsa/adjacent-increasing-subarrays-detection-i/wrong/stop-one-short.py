def has_increasing_subarrays(nums: list[int], k: int) -> bool:
    # Wrong on purpose: the start index stops one short of n - 2k.
    n = len(nums)
    run = [1] * n
    for i in range(1, n):
        if nums[i] > nums[i - 1]:
            run[i] = run[i - 1] + 1
    for a in range(n - 2 * k):
        if run[a + k - 1] >= k and run[a + 2 * k - 1] >= k:
            return True
    return False
