MOD = 10 ** 9 + 7


def count_special_subsequences(nums: list[int]) -> int:
    # zeros: ways to pick only 0s so far; ones: 0s then 1s; twos: 0s, then 1s, then 2s.
    zeros = ones = twos = 0
    for x in nums:
        if x == 0:
            zeros = (2 * zeros + 1) % MOD
        elif x == 1:
            ones = (2 * ones + zeros) % MOD
        else:
            twos = (2 * twos + ones) % MOD
    return twos
