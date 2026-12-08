"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_distinct(rng):
    # Distinct values spread over the whole allowed range, so the front travels far before most removals.
    return {"nums": rng.sample(range(-10**9, 10**9 + 1), N)}


def descending_run(rng):
    # Strictly decreasing: each value sits at the far end when it is needed.
    return {"nums": [N - i for i in range(N)]}


def rotated_run(rng):
    # An increasing run cut at a seeded point and turned round, so the front rarely has far to go.
    start = rng.int(N // 4, N // 2)
    values = list(range(N))
    return {"nums": values[start:] + values[:start]}
