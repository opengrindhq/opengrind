"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 400


def random_grid(rng):
    return {"matrix": [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]}


def sparse_grid(rng):
    return {"matrix": [[1 if rng.int(1, 10) == 1 else 0 for _ in range(N)] for _ in range(N)]}


def serpentine(rng):
    # Full rows joined by single coins at alternating ends: one long chain of coins.
    grid = []
    for r in range(N):
        if r % 2 == 0:
            grid.append([1] * N)
        elif r % 4 == 1:
            grid.append([0] * (N - 1) + [1])
        else:
            grid.append([1] + [0] * (N - 1))
    return {"matrix": grid}
