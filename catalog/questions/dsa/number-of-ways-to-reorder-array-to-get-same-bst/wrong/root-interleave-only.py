from math import comb

MOD = 10**9 + 7


def num_of_ways(nums: list[int]) -> int:
    # Wrong on purpose: counts only how the root's two sides interleave, ignoring the order inside each side.
    root = nums[0]
    left_size = sum(1 for v in nums if v < root)
    right_size = len(nums) - 1 - left_size
    return (comb(left_size + right_size, left_size) - 1) % MOD
