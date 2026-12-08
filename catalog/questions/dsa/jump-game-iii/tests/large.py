"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_cells(rng):
    arr = [rng.int(0, N - 1) for _ in range(N)]
    return {"arr": arr, "start": rng.int(0, N - 1)}


def ones_with_one_zero(rng):
    # Every cell is 1 except one zero, so the only way out is a long walk one cell at a time.
    arr = [1] * N
    arr[rng.int(0, N - 1)] = 0
    return {"arr": arr, "start": rng.int(0, N - 1)}


def no_zero_cells(rng):
    arr = [rng.int(1, N - 1) for _ in range(N)]
    return {"arr": arr, "start": rng.int(0, N - 1)}
