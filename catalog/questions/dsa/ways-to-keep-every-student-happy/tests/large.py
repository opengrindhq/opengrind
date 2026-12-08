"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_thresholds(rng):
    return {"nums": [rng.int(0, N - 1) for _ in range(N)]}


def rising_thresholds(rng):
    return {"nums": list(range(N))}


def zero_thresholds(rng):
    return {"nums": [0] * N}
