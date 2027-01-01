from collections import Counter

MOD = 1_000_000_007


def count_gp(nums: list[int], ratio: int) -> int:
    left = Counter()
    right = Counter(nums)
    total = 0
    for x in nums:
        right[x] -= 1
        made = 0
        rest = x % ratio
        if rest == 0:
            first = x // ratio
            last = x * ratio
            before = left[first]
            after = right[last]
            made = before * after
        total = (total + made) % MOD
        left[x] += 1
    return total
