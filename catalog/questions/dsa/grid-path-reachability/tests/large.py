N = 100


def big_random(rng):
    grid = []
    for r in range(N):
        row = []
        for c in range(N):
            row.append(1 if rng.int(0, 9) >= 3 else 0)
        grid.append(row)
    grid[0][0] = 1
    return {"grid": grid, "x": rng.int(0, N - 1), "y": rng.int(0, N - 1)}


def big_full(rng):
    return {"grid": [[1] * N for _ in range(N)], "x": N - 1, "y": N - 1}


def big_wall(rng):
    grid = [[1] * N for _ in range(N)]
    for r in range(1, N):
        grid[r][50] = 0
    return {"grid": grid, "x": N - 1, "y": N - 1}
