"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)], "k": rng.int(0, 1_000_000_000)}


def all_zeros(rng):
    return {"nums": [0] * N, "k": 1_000_000_000}


def ramp(rng):
    return {"nums": [i * 10_000 for i in range(N)], "k": 500_000_000}
