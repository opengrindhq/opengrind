MOD = 10**9 + 7


def sum_of_power(nums: list[int]) -> int:
    values = sorted(nums)
    total = 0
    running = 0  # the weakest strength of every group of the heroes so far, added up
    for v in values:
        square = v * v % MOD
        weakest_sum = (running + v) % MOD  # v joins each of those groups, or stands alone
        added = square * weakest_sum % MOD
        total = (total + added) % MOD
        running = (2 * running + v) % MOD
    return total
