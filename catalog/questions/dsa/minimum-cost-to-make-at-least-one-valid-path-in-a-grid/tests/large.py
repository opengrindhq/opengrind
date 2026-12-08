"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def large_all_away(rng):
    return {"grid": [[2] * 100 for _ in range(100)]}


def large_random_grid(rng):
    return {"grid": [[rng.int(1, 4) for _ in range(100)] for _ in range(100)]}


def large_cycle_grid(rng):
    grid = []
    for r in range(80):
        row = []
        for c in range(80):
            # Form 2x2 cycles: top-left 1, top-right 3, bottom-right 2, bottom-left 4
            pattern = [[1, 3], [4, 2]]
            row.append(pattern[r % 2][c % 2])
        grid.append(row)
    return {"grid": grid}


def large_snake(rng):
    # A single winding free route of about 9,800 cells: right along even rows, left along odd rows
    grid = []
    for r in range(99):
        if r % 2 == 0:
            row = [1] * 100
            row[99] = 3
        else:
            row = [2] * 100
            row[0] = 3
        grid.append(row)
    grid[98][99] = 1
    return {"grid": grid}
