from collections import Counter

MOD = 1_000_000_007


def count_nice_pairs(nums):
    # Rearranging the condition gives nums[i] - rev(nums[i]) == nums[j] - rev(nums[j]), so only equal keys can pair up.
    keys = Counter(x - int(str(x)[::-1]) for x in nums)
    return sum(c * (c - 1) // 2 for c in keys.values()) % MOD
