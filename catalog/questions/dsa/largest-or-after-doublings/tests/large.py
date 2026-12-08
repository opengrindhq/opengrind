"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_case(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "k": rng.int(1, 15)}


def all_ones(rng):
    # Every element is 1 and every doubling counts: the answer is 2^15 OR 1.
    return {"nums": [1] * N, "k": 15}


def rising_spread(rng):
    # Distinct values rising in steps of 10,000, so no shortcut skips the scan.
    return {"nums": [i * 10_000 + 1 for i in range(N)], "k": 15}
