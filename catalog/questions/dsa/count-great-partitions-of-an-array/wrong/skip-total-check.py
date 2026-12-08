def count_partitions(nums: list[int], k: int) -> int:
    # Wrong on purpose: no check that the total is at least 2k, so the two failing sides can overlap.
    MOD = 10**9 + 7
    small = [0] * k
    small[0] = 1
    for v in nums:
        if v >= k:
            continue
        for s in range(k - 1, v - 1, -1):
            small[s] = (small[s] + small[s - v]) % MOD
    bad = sum(small) % MOD
    return (pow(2, len(nums), MOD) - 2 * bad) % MOD
