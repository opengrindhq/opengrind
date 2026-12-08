"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10_000
Q = 50_000


def random_queries(rng):
    return {"n": N, "queries": [[rng.int(0, 1), rng.int(0, N - 1), rng.int(0, 100_000)] for _ in range(Q)]}


def every_row_once(rng):
    rows = list(range(N))
    rng.shuffle(rows)
    return {"n": N, "queries": [[0, r, rng.int(0, 100_000)] for r in rows]}


def max_values(rng):
    return {"n": N, "queries": [[rng.int(0, 1), rng.int(0, N - 1), 100_000] for _ in range(Q)]}
