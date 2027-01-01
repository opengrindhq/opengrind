MOD = 10**9 + 7


def min_max_sums(nums: list[int], k: int) -> int:
    n = len(nums)

    def extend(last: int, size: int, low: int, high: int) -> int:
        # The sum for the subsequence that ends at `last`, and for every longer one that starts with it.
        share = low + high
        if size < k:
            for nxt in range(last + 1, n):
                value = nums[nxt]
                share += extend(nxt, size + 1, min(low, value), max(high, value))
        return share % MOD

    total = 0
    for first in range(n):
        added = extend(first, 1, nums[first], nums[first])
        total = (total + added) % MOD
    return total
