def count_partitions(nums: list[int], k: int) -> int:
    MOD = 10**9 + 7
    if sum(nums) < 2 * k:
        return 0
    # small[s] counts the groups of small elements (each below k) whose sum is exactly s.
    small = [0] * k
    small[0] = 1
    for v in nums:
        if v >= k:
            continue
        for s in range(k - 1, v - 1, -1):
            small[s] = (small[s] + small[s - v]) % MOD
    # A failing group sums to less than k, so it holds only small elements.
    bad = sum(small) % MOD
    return (pow(2, len(nums), MOD) - 2 * bad) % MOD
