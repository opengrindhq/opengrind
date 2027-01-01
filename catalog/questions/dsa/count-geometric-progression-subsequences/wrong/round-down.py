from collections import Counter

MOD = 1_000_000_007


def count_gp(nums: list[int], ratio: int) -> int:
    # Wrong on purpose: divides without checking the remainder, so 5 / 2 is taken as 2.
    right = Counter(nums)
    left = Counter()
    total = 0
    for x in nums:
        right[x] -= 1
        total += left[x // ratio] * right[x * ratio]
        left[x] += 1
    return total % MOD
