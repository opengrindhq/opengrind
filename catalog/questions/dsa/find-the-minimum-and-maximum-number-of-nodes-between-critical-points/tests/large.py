"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def alternating(rng):
    # Low and high values take turns, so every node in the middle is a turning point.
    return {"head": [1 if i % 2 == 0 else 100_000 for i in range(N)]}


def random_walk(rng):
    # Values drift up and down by a random step, so turning points come and go all along the list.
    values = []
    value = 50_000
    for _ in range(N):
        value = min(100_000, max(1, value + rng.int(-300, 300)))
        values.append(value)
    return {"head": values}


def two_peaks(rng):
    # A long flat run with one peak near the start and one near the end, far apart.
    values = [7] * N
    values[10] = 9
    values[N - 20] = 9
    return {"head": values}
