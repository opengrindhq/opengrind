MOD = 1_000_000_007


def reverse(x):
    return int(str(x)[::-1])  # int() drops the leading zeros


def count_nice_pairs(nums):
    total = 0
    n = len(nums)
    for i in range(n - 1):
        for j in range(i + 1, n):
            left = nums[i] + reverse(nums[j])
            right = nums[j] + reverse(nums[i])
            if left == right:
                total += 1
    return total % MOD
