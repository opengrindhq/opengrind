"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

N = 10_000


def random_values(rng):
    return {"arr": [rng.int(-10 ** 9, 10 ** 9) for _ in range(N)]}


def random_mid(rng):
    size = rng.int(50, 200)
    return {"arr": [rng.int(-100, 100) for _ in range(size)]}


def ascending(rng):
    return {"arr": list(range(1, N + 1))}


def descending(rng):
    return {"arr": list(range(N, 0, -1))}
