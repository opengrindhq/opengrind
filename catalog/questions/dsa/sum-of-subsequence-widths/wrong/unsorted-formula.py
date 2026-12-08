def sum_subseq_widths(nums: list[int]) -> int:
    # Wrong on purpose: the sorted-order formula is applied to the array as it was given.
    MOD = 10**9 + 7
    n = len(nums)
    power = [1] * n
    for i in range(1, n):
        power[i] = power[i - 1] * 2 % MOD
    total = 0
    for i, value in enumerate(nums):
        total += value * (power[i] - power[n - 1 - i])
    return total % MOD
