def sum_subseq_widths(nums: list[int]) -> int:
    MOD = 10**9 + 7
    nums = sorted(nums)
    n = len(nums)
    power = [1] * n
    for k in range(1, n):
        power[k] = power[k - 1] * 2 % MOD
    total = 0
    for i, value in enumerate(nums):
        largest_in = power[i]  # the i values before it are each in or out
        smallest_in = power[n - 1 - i]  # so are the values after it
        added = value * (largest_in - smallest_in)
        total += added
    return total % MOD
