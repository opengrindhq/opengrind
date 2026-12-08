# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_tasks(rng):
    k = 100000
    rows = [rng.int(0, N - 1) for _ in range(k)]
    cols = [rng.int(0, N - 1) for _ in range(k)]
    return {"n": N, "rows": rows, "cols": cols}


def distinct_diagonal(rng):
    # Each task touches a new row and a new column, so the count shrinks steadily.
    rows = list(range(N))
    cols = list(range(N))
    rng.shuffle(rows)
    rng.shuffle(cols)
    return {"n": N, "rows": rows, "cols": cols}


def sparse_hits(rng):
    # Half as many tasks, with rows all different and columns often repeated.
    k = 50000
    rows = rng.sample(list(range(N)), k)
    cols = [rng.int(0, N - 1) for _ in range(k)]
    return {"n": N, "rows": rows, "cols": cols}
