def has_increasing_subarrays(nums: list[int], k: int) -> bool:
    n = len(nums)
    run = [1] * n  # length of the strictly increasing stretch that ends at each index
    for i in range(1, n):
        if nums[i] > nums[i - 1]:
            run[i] = run[i - 1] + 1
    for a in range(n - 2 * k + 1):
        if run[a + k - 1] >= k and run[a + 2 * k - 1] >= k:
            return True
    return False
