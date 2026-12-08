"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def random_tree(rng):
    # Each employee after the first reports to a random earlier one; the list is then shuffled.
    subs = {i: [] for i in range(1, N + 1)}
    for i in range(2, N + 1):
        subs[rng.int(1, i - 1)].append(i)
    rows = [[i, rng.int(-100, 100), subs[i]] for i in range(1, N + 1)]
    rng.shuffle(rows)
    return {"employees": rows, "id": 1}


def deep_chain(rng):
    rows = [[i, rng.int(-100, 100), [i + 1] if i < N else []] for i in range(1, N + 1)]
    return {"employees": rows, "id": 1}


def star_at_limit(rng):
    rows = [[1, 100, list(range(2, N + 1))]] + [[i, 100, []] for i in range(2, N + 1)]
    return {"employees": rows, "id": 1}
