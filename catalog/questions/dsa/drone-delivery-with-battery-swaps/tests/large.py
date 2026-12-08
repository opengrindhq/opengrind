N = 30


def random_grid(rng):
    grid = []
    for r in range(N):
        row = []
        for c in range(N):
            cell = rng.int(0, 9)
            row.append(1 if cell >= 8 else (2 if cell == 7 else 0))
        grid.append(row)
    grid[0][0] = 0
    grid[N - 1][N - 1] = 0
    return {"grid": grid, "depot": [0, 0], "customer": [N - 1, N - 1], "battery": rng.int(1, 40), "vouchers": rng.int(0, 4)}


def open_field(rng):
    grid = [[0] * N for _ in range(N)]
    return {"grid": grid, "depot": [0, 0], "customer": [N - 1, N - 1], "battery": 40, "vouchers": 4}


def patterned_grid(rng):
    grid = [[2 if (r + c) % 11 == 0 else 0 for c in range(N)] for r in range(N)]
    return {"grid": grid, "depot": [0, 0], "customer": [N - 1, N - 1], "battery": 12, "vouchers": 3}
