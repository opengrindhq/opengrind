"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def big_primes(rng):
    # 100 different primes up to 1000, in increasing order, with the largest n the limits allow.
    candidates = [v for v in range(2, 1001) if all(v % d for d in range(2, int(v ** 0.5) + 1))]
    chosen = rng.sample(candidates, 100)
    chosen.sort()
    return {"n": 100_000, "primes": chosen}
