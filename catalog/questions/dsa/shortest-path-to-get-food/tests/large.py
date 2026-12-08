"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

SIZE = 200


def open_field(rng):
    grid = [["O"] * SIZE for _ in range(SIZE)]
    grid[0][0] = "*"
    grid[SIZE - 1][SIZE - 1] = "#"
    return {"grid": grid}


def random_maze(rng):
    grid = [["X" if rng.int(1, 100) <= 30 else "O" for _ in range(SIZE)] for _ in range(SIZE)]
    grid[0][0] = "*"
    for _ in range(3):
        grid[rng.int(100, SIZE - 1)][rng.int(100, SIZE - 1)] = "#"
    return {"grid": grid}


def serpentine(rng):
    # Even rows are open; odd rows are walls with one gap, alternating left and right.
    grid = []
    for r in range(SIZE):
        if r % 2 == 0:
            row = ["O"] * SIZE
        else:
            row = ["X"] * SIZE
            row[SIZE - 1 if (r // 2) % 2 == 0 else 0] = "O"
        grid.append(row)
    grid[0][0] = "*"
    grid[SIZE - 1][SIZE - 1] = "#"
    return {"grid": grid}
