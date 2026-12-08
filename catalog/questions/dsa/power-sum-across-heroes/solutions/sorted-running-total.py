MOD = 10**9 + 7


def sum_of_power(nums: list[int]) -> int:
    values = sorted(nums)
    total = 0
    # running is the sum, over the weaker heroes, of each one's strength times 2 to the power of
    # the number of heroes between it and the current hero.
    running = 0
    for v in values:
        total = (total + v * v % MOD * ((v + running) % MOD)) % MOD
        running = (2 * running + v) % MOD
    return total
