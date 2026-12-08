MOD = 1_000_000_007


def count_nice_pairs(nums):
    total = 0
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            if nums[i] + int(str(nums[j])[::-1]) == nums[j] + int(str(nums[i])[::-1]):
                total += 1
    return total % MOD
