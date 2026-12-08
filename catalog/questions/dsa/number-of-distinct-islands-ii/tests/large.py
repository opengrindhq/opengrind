"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def _is_edge(i, j):
    return i == 0 or j == 0 or i == N - 1 or j == N - 1


def sparse_islands(rng):
    # About a third of the interior is land: many small islands of varied shapes.
    grid = []
    for i in range(N):
        row = []
        for j in range(N):
            land = not _is_edge(i, j) and rng.int(0, 99) < 35
            row.append(1 if land else 0)
        grid.append(row)
    return {"grid": grid}


def fat_blobs(rng):
    # Most of the interior is land: a few large islands with irregular edges.
    grid = []
    for i in range(N):
        row = []
        for j in range(N):
            land = not _is_edge(i, j) and rng.int(0, 99) < 62
            row.append(1 if land else 0)
        grid.append(row)
    return {"grid": grid}


def checkerboard(rng):
    # Every interior cell with an even row plus column is a lone land cell. None touch side to side,
    # so each one is an island of a single cell, and they are all the same shape.
    grid = []
    for i in range(N):
        row = []
        for j in range(N):
            land = not _is_edge(i, j) and (i + j) % 2 == 0
            row.append(1 if land else 0)
        grid.append(row)
    return {"grid": grid}
