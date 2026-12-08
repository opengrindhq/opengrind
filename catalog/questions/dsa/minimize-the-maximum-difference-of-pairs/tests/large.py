"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    # Random values across the whole range, with p at its largest allowed value.
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)], "p": N // 2}


def dense_values(rng):
    # Many repeated values from a small range; p is large, so most values must be paired.
    return {"nums": [rng.int(0, 1_000) for _ in range(N)], "p": 30_000}


def spread_values(rng):
    # The largest and smallest allowed values are both present; one pair is asked for.
    return {"nums": [1_000_000_000, 0] + [rng.int(0, 1_000_000_000) for _ in range(N - 2)], "p": 1}
