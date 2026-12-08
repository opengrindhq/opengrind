"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_random(rng):
    return {"n": 50_000, "batteries": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def large_skewed(rng):
    # Almost every battery lasts one minute; three are at the limit. The answer is about a billion.
    batteries = [1] * (N - 3) + [1_000_000_000] * 3
    rng.shuffle(batteries)
    return {"n": 3, "batteries": batteries}


def large_equal_count(rng):
    # One computer per battery: the answer is decided by the smallest few, not the total.
    return {"n": N, "batteries": [rng.int(1, 1_000_000_000) for _ in range(N)]}
