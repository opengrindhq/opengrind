"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100
M = 100


def random_field(rng):
    # Costs from 1 to 100 with about one cell in five a wall. Start top-left, target bottom-right.
    grid = [[0 if rng.int(1, 5) == 1 else rng.int(1, 100) for _ in range(M)] for _ in range(N)]
    grid[0][0] = 1
    grid[N - 1][M - 1] = 100
    return {"master": {"grid": grid, "start": [0, 0], "target": [N - 1, M - 1]}}


def snake_maze(rng):
    # Every other row is a corridor, joined to the next one at alternating ends: one long winding route.
    grid = []
    for r in range(N):
        if r % 2 == 0:
            grid.append([rng.int(1, 100) for _ in range(M)])
        else:
            gap = M - 1 if (r // 2) % 2 == 0 else 0
            grid.append([rng.int(1, 100) if c == gap else 0 for c in range(M)])
    return {"master": {"grid": grid, "start": [0, 0], "target": [N - 2, 0]}}


def random_mid(rng):
    # A quarter of the cells are walls. Start and target sit on open cells near the middle.
    grid = [[0 if rng.int(1, 4) == 1 else rng.int(1, 100) for _ in range(M)] for _ in range(N)]
    start = [rng.int(10, 89), rng.int(10, 89)]
    target = [rng.int(10, 89), rng.int(10, 89)]
    grid[start[0]][start[1]] = 9
    grid[target[0]][target[1]] = 9
    return {"master": {"grid": grid, "start": start, "target": target}}
