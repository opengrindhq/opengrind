# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 300


def large_random(rng):
    # Seven cells in ten are usable. The start and the destination are forced usable.
    grid = [[1 if rng.int(0, 9) < 7 else 0 for _ in range(N)] for _ in range(N)]
    grid[0][0] = 1
    grid[0][1] = 1
    grid[1][0] = 1
    grid[N - 1][N - 2] = 1
    grid[N - 2][N - 1] = 1
    grid[N - 1][N - 1] = 1
    return {"grid": grid, "x": N - 1, "y": N - 1}


def large_snake(rng):
    # Full rows alternate with rows that have a single gap at one end, forcing a long serpentine route.
    grid = []
    for r in range(N):
        if r % 2 == 0:
            grid.append([1] * N)
        else:
            row = [0] * N
            row[N - 1 if (r // 2) % 2 == 0 else 0] = 1
            grid.append(row)
    return {"grid": grid, "x": N - 1, "y": 0}


def large_open(rng):
    # Every cell usable: the answer is the number of rows crossed.
    return {"grid": [[1] * N for _ in range(N)], "x": N - 1, "y": N - 1}
