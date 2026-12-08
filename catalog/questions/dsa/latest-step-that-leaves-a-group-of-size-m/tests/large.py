"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    arr = list(range(1, N + 1))
    rng.shuffle(arr)
    return {"arr": arr, "m": rng.int(1, 50)}


def random_row_small_m(rng):
    arr = list(range(1, N + 1))
    rng.shuffle(arr)
    return {"arr": arr, "m": rng.int(1, 3)}


def reverse_row(rng):
    # Filled from the right end: each step joins the group to its right.
    return {"arr": list(range(N, 0, -1)), "m": N // 2}
