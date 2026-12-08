"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 100
N = 100


def random_grid(rng):
    # Each cell is at most the cell to its left and the cell above it, so both directions stay sorted.
    grid = []
    for i in range(M):
        row = []
        for j in range(N):
            cap = 100
            if j > 0:
                cap = min(cap, row[j - 1])
            if i > 0:
                cap = min(cap, grid[i - 1][j])
            row.append(rng.int(max(-100, cap - 15), cap))
        grid.append(row)
    return {"grid": grid}


def all_negative(rng):
    # Every cell at the lowest value: the whole grid counts.
    return {"grid": [[-100] * N for _ in range(M)]}


def staircase(rng):
    # Going right drops a value by one and going down drops it by two, clamped at the lowest value.
    return {"grid": [[max(-100, 100 - 2 * i - j) for j in range(N)] for i in range(M)]}
