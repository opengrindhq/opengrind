"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_grid(rng):
    grid = [[rng.int(0, 100_000) for _ in range(N)] for _ in range(N)]
    limits = [rng.int(0, N) for _ in range(N)]
    return {"grid": grid, "limits": limits, "k": rng.int(0, min(N * N, sum(limits)))}


def full_grid(rng):
    # Every cell at the value limit and every row may take a full row: k is the largest allowed.
    grid = [[100_000] * N for _ in range(N)]
    limits = [N] * N
    return {"grid": grid, "limits": limits, "k": min(N * N, sum(limits))}


def sparse_grid(rng):
    # Most cells are zero, so the picks come from a few large values.
    grid = [[0 if rng.int(0, 9) < 8 else rng.int(0, 100_000) for _ in range(N)] for _ in range(N)]
    limits = [rng.int(0, N) for _ in range(N)]
    return {"grid": grid, "limits": limits, "k": rng.int(0, min(N * N, sum(limits)))}
