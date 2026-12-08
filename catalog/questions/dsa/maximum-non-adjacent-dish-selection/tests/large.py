"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"dishes": [rng.int(0, 9) for _ in range(N)]}


def long_runs(rng):
    # Blocks of one type, 1 to 60 dishes long, so many runs are longer than two.
    out = []
    while len(out) < N:
        out.extend([rng.int(0, 500)] * rng.int(1, 60))
    return {"dishes": out[:N]}


def full_row(rng):
    # Every dish has the largest type value: one long run.
    return {"dishes": [1_000_000_000] * N}
