"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def full_block(rng):
    # Every cell at the top of the range: only the whole grid adds up to the target.
    return {"matrix": [[1000] * N for _ in range(N)], "target": 10_000_000}


def random_grid(rng):
    # Random cells across the whole range, with a small target so a few blocks land on it.
    return {"matrix": [[rng.int(-1000, 1000) for _ in range(N)] for _ in range(N)], "target": rng.int(-50, 50)}


def sparse_zeros(rng):
    # Mostly zeros, so many blocks sum to zero.
    grid = [[0] * N for _ in range(N)]
    for _ in range(40):
        grid[rng.int(0, N - 1)][rng.int(0, N - 1)] = rng.int(-1000, 1000)
    return {"matrix": grid, "target": 0}


def checker_board(rng):
    # Alternating 1 and -1: many blocks sum to zero.
    return {"matrix": [[1 if (r + c) % 2 == 0 else -1 for c in range(N)] for r in range(N)], "target": 0}
