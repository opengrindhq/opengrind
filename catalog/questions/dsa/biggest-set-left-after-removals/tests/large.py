"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

N = 20_000


def random_pool(rng):
    return {
        "first": [rng.int(1, 10_000) for _ in range(N)],
        "second": [rng.int(1, 10_000) for _ in range(N)],
    }


def all_distinct(rng):
    values = rng.sample(range(1, 1_000_000_001), 2 * N)
    return {"first": values[:N], "second": values[N:]}


def lopsided(rng):
    # The first list is one huge value repeated; the second list holds small values.
    return {"first": [1_000_000_000] * N, "second": [rng.int(1, 50) for _ in range(N)]}
