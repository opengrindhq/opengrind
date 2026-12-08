"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_heights(rng):
    return {"obstacles": [rng.int(1, 10_000_000) for _ in range(N)]}


def all_max(rng):
    # Every obstacle at the top height: every obstacle can follow every earlier one.
    return {"obstacles": [10_000_000] * N}


def stepping_up(rng):
    # A course that climbs the whole way, so the answer at the end is the full length.
    return {"obstacles": [i * 100 + 1 for i in range(N)]}
