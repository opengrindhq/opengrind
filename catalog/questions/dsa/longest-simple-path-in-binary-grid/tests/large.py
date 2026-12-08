def random_grid_a(rng):
    grid = [[1 if rng.int(1, 10) <= 6 else 0 for _ in range(6)] for _ in range(6)]
    grid[0][0] = 1
    grid[5][5] = 1
    return {"grid": grid, "sx": 0, "sy": 0, "dx": 5, "dy": 5}


def random_grid_b(rng):
    grid = [[1 if rng.int(1, 10) <= 7 else 0 for _ in range(8)] for _ in range(4)]
    grid[0][0] = 1
    grid[3][7] = 1
    return {"grid": grid, "sx": 0, "sy": 0, "dx": 3, "dy": 7}


def random_grid_c(rng):
    grid = [[1 if rng.int(1, 10) <= 5 else 0 for _ in range(7)] for _ in range(5)]
    grid[4][0] = 1
    grid[0][6] = 1
    return {"grid": grid, "sx": 0, "sy": 6, "dx": 4, "dy": 0}
