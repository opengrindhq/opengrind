MOD = 10**9 + 7


def sum_of_power(nums: list[int]) -> int:
    # Wrong on purpose: heroes with the same strength are counted once.
    values = sorted(set(nums))
    total = 0
    running = 0
    for v in values:
        total = (total + v * v % MOD * ((v + running) % MOD)) % MOD
        running = (2 * running + v) % MOD
    return total
