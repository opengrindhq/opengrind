from collections import Counter


def count_gp(nums: list[int], ratio: int) -> int:
    # Wrong on purpose: the total is never reduced modulo 10^9 + 7.
    right = Counter(nums)
    left = Counter()
    total = 0
    for x in nums:
        right[x] -= 1
        if x % ratio == 0:
            total += left[x // ratio] * right[x * ratio]
        left[x] += 1
    return total
