"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 300


def all_water(rng):
    return {"grid": [[0] * M for _ in range(M)]}


def sparse_land(rng):
    # About 3 cells in 100 are land, scattered at random, so the blocked cells cut small pockets off the open sea.
    return {"grid": [[1 if rng.int(0, 99) < 3 else 0 for _ in range(M)] for _ in range(M)]}


def corridor(rng):
    # A land wall every fourth row, open by a few cells at alternating ends. The free water left is one
    # long path that winds back and forth through the whole grid.
    grid = [[0] * M for _ in range(M)]
    for r in range(3, M, 4):
        gap_right = (r // 4) % 2 == 0
        for c in range(M):
            in_gap = c >= M - 4 if gap_right else c < 4
            if not in_gap:
                grid[r][c] = 1
    return {"grid": grid}


def one_rock(rng):
    grid = [[0] * M for _ in range(M)]
    grid[M // 2][M // 3] = 1
    return {"grid": grid}
