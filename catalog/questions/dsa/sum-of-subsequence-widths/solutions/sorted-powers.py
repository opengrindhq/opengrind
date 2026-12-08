def sum_subseq_widths(nums: list[int]) -> int:
    MOD = 10**9 + 7
    nums = sorted(nums)
    n = len(nums)
    power = [1] * n
    for i in range(1, n):
        power[i] = power[i - 1] * 2 % MOD
    total = 0
    for i, value in enumerate(nums):
        # In sorted order, value is the largest in power[i] subsequences and the smallest in power[n - 1 - i].
        total += value * (power[i] - power[n - 1 - i])
    return total % MOD
