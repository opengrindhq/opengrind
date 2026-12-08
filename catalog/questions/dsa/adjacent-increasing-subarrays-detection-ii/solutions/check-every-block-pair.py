def max_increasing_subarrays(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    for a in range(n):
        for k in range(1, n + 1):
            b = a + k
            if b + k > n:
                break
            first_ok = all(nums[t] < nums[t + 1] for t in range(a, a + k - 1))
            second_ok = all(nums[t] < nums[t + 1] for t in range(b, b + k - 1))
            if first_ok and second_ok:
                best = max(best, k)
    return best
