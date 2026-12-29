from itertools import product

MOD = 10**9 + 7


def number_of_ways(n: int, x: int, y: int) -> int:
    total = 0
    # placement[p] is the stage of performer p.
    for placement in product(range(1, x + 1), repeat=n):
        bands = len(set(placement))
        events = pow(y, bands, MOD)
        total = (total + events) % MOD
    return total
