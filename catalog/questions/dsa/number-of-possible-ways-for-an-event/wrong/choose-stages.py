from math import comb

MOD = 10**9 + 7


def number_of_ways(n: int, x: int, y: int) -> int:
    # Wrong on purpose: the k bands take k stages as a set, so their order is never counted.
    stirling = [0] * (n + 1)
    stirling[0] = 1
    for i in range(1, n + 1):
        for k in range(i, 0, -1):
            stirling[k] = (k * stirling[k] + stirling[k - 1]) % MOD
        stirling[0] = 0

    total = 0
    for k in range(1, min(n, x) + 1):
        total = (total + stirling[k] * comb(x, k) % MOD * pow(y, k, MOD)) % MOD
    return total
