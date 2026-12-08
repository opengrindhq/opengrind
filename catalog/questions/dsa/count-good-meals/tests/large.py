"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 2**20


def all_equal_big(rng):
    # Every pair sums to 2^20, so the answer is C(100,000, 2) and goes past the modulus.
    return {"deliciousness": [TOP // 2] * N}


def random_spread(rng):
    return {"deliciousness": [rng.int(0, TOP) for _ in range(N)]}


def paired_sums(rng):
    # Each score comes with a partner that makes a power of two when that partner is in range.
    values = []
    for _ in range(N // 2):
        x = rng.int(0, TOP)
        p = 1 << rng.int(0, 20)
        y = p - x if 0 <= p - x <= TOP else x
        values.append(x)
        values.append(y)
    return {"deliciousness": values}
