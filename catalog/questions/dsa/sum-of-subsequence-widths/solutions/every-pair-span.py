def sum_subseq_widths(nums: list[int]) -> int:
    MOD = 10**9 + 7
    nums = sorted(nums)
    n = len(nums)
    total = 0
    for i in range(n):
        for j in range(i + 1, n):
            low, high = nums[i], nums[j]
            width = high - low
            between = j - i - 1
            ways = pow(2, between, MOD)  # each value between them is in or out
            added = width * ways
            total += added
    return total % MOD
