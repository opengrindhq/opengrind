def sum_subseq_widths(nums: list[int]) -> int:
    MOD = 10**9 + 7
    nums = sorted(nums)
    n = len(nums)
    total = 0
    for i in range(n):
        for j in range(i + 1, n):
            # Any subset of the values strictly between positions i and j can join the pair.
            total += (nums[j] - nums[i]) * pow(2, j - i - 1, MOD)
    return total % MOD
