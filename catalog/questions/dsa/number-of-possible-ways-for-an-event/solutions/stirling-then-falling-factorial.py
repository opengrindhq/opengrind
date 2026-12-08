MOD = 10**9 + 7


def number_of_ways(n: int, x: int, y: int) -> int:
    # stirling[k]: ways to split the performers so far into exactly k non-empty bands.
    stirling = [0] * (n + 1)
    stirling[0] = 1
    for i in range(1, n + 1):
        # Descending k keeps stirling[k - 1] at its value from before this performer.
        for k in range(i, 0, -1):
            stirling[k] = (k * stirling[k] + stirling[k - 1]) % MOD
        stirling[0] = 0

    total = 0
    arrangements = 1  # x * (x - 1) * ... : give k bands their own stages, in order
    scores = 1  # y to the power k
    for k in range(1, min(n, x) + 1):
        arrangements = arrangements * (x - k + 1) % MOD
        scores = scores * y % MOD
        total = (total + stirling[k] * arrangements % MOD * scores) % MOD
    return total
