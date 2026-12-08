MOD = 10 ** 9 + 7


def count_special_subsequences(nums: list[int]) -> int:
    # Wrong on purpose: a 2 adds the new starts but never extends the subsequences already built.
    zeros = ones = twos = 0
    for x in nums:
        if x == 0:
            zeros = (2 * zeros + 1) % MOD
        elif x == 1:
            ones = (2 * ones + zeros) % MOD
        else:
            twos = (twos + ones) % MOD
    return twos
