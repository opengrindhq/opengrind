MOD = 10**9 + 7


def sum_of_power(nums: list[int]) -> int:
    values = sorted(nums)
    total = 0
    for i, top in enumerate(values):
        square = top * top
        added = square * top  # the group of this hero alone
        total += added
        for j in range(i):
            weakest = values[j]
            between = i - j - 1
            ways = pow(2, between, MOD)  # each hero between them is in or out
            added = square * weakest * ways
            total += added
    return total % MOD
