from collections import Counter

MOD = 1_000_000_007


def count_nice_pairs(nums):
    # nums[i] + rev(nums[j]) == nums[j] + rev(nums[i]) is the same as
    # nums[i] - rev(nums[i]) == nums[j] - rev(nums[j]), so only equal keys pair up.
    keys = []
    for x in nums:
        reversed_x = int(str(x)[::-1])  # int() drops the leading zeros
        key = x - reversed_x
        keys.append(key)

    counts = Counter(keys)
    total = 0
    for shared, size in counts.items():
        pairs = size * (size - 1) // 2
        total += pairs
    return total % MOD
