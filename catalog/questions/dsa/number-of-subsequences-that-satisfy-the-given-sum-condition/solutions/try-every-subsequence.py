def num_subseq(nums: list[int], target: int) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    count = 0
    for mask in range(1, 1 << n):
        chosen = [nums[i] for i in range(n) if mask >> i & 1]
        if min(chosen) + max(chosen) <= target:
            count += 1
    return count % MOD
