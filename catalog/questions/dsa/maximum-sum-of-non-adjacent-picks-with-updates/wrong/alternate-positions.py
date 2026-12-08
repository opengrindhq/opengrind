MOD = 10**9 + 7


def best_picks_sum_after_updates(nums: list[int], queries: list[list[int]]) -> int:
    # Wrong on purpose: takes every other element, whichever parity has the larger sum, and never mixes them.
    nums = list(nums)
    total = 0
    for pos, value in queries:
        nums[pos] = value
        even = sum(nums[0::2])
        odd = sum(nums[1::2])
        total = (total + max(0, even, odd)) % MOD
    return total
