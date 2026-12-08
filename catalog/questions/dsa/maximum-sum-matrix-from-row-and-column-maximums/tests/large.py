"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_rows(rng):
    rows = [rng.int(0, 10_000) for _ in range(N)]
    top = max(rows)
    cols = [rng.int(0, top) for _ in range(N)]
    cols[rng.int(0, N - 1)] = top
    return {"row_max": rows, "col_max": cols}


def rising_rows(rng):
    # Row bounds rise while column bounds fall, so no shortcut skips the work.
    rows = [i * 10_000 // N for i in range(N)]
    cols = [(N - 1 - i) * 10_000 // N for i in range(N)]
    return {"row_max": rows, "col_max": cols}


def full_rows(rng):
    # Every bound at the limit: the largest possible answer.
    return {"row_max": [10_000] * N, "col_max": [10_000] * N}
