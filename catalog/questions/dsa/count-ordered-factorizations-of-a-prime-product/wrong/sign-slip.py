import math


def count_factorizations(nums: list[int]) -> int:
    MOD = 1000000007
    total = sum(nums)
    ways = [0] * (total + 1)
    for m in range(1, total + 1):
        w = 1
        for a in nums:
            w *= math.comb(a + m - 1, m - 1)
        ways[m] = w
    result = 0
    for k in range(1, total + 1):
        # Wrong on purpose: the sign of the forced-ones terms is never flipped.
        result += sum(math.comb(k, j) * ways[k - j] for j in range(k + 1))
    return result % MOD
