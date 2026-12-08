"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10**9, 10**9) for _ in range(N)]}


def sparse_zeros(rng):
    # Signs are random and a zero turns up about once in a thousand values, so runs keep breaking.
    row = []
    for _ in range(N):
        if rng.int(0, 1000) == 0:
            row.append(0)
        else:
            v = rng.int(1, 10**9)
            row.append(v if rng.int(0, 1) == 0 else -v)
    return {"nums": row}


def all_negative(rng):
    return {"nums": [rng.int(-10**9, -1) for _ in range(N)]}
