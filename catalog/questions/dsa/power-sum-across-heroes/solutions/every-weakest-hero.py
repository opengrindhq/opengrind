MOD = 10**9 + 7


def sum_of_power(nums: list[int]) -> int:
    values = sorted(nums)
    total = 0
    for i, top in enumerate(values):
        total += top * top * top  # the group of this hero alone
        for j in range(i):
            # values[j] is the weakest member. The heroes strictly between j and i may join or not.
            total += top * top * values[j] * pow(2, i - j - 1, MOD)
    return total % MOD
