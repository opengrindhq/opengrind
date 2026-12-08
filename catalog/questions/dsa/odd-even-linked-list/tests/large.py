"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LOW = -1_000_000
HIGH = 1_000_000


def big_random(rng):
    return {"head": [rng.int(LOW, HIGH) for _ in range(N)]}


def big_extremes(rng):
    return {"head": [HIGH if i % 2 == 0 else LOW for i in range(N)]}


def big_odd(rng):
    return {"head": [rng.int(LOW, HIGH) for _ in range(N - 1)]}
