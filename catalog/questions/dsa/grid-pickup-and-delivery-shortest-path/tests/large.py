N = 300


def random_field(rng):
    # About one cell in five is an obstacle; three random cells become S, P and D.
    grid = [['#' if rng.int(0, 4) == 0 else '.' for _ in range(N)] for _ in range(N)]
    cells = rng.sample(list(range(N * N)), 3)
    for mark, cell in zip('SPD', cells):
        grid[cell // N][cell % N] = mark
    return {'grid': grid}


def open_field(rng):
    # No obstacles: start bottom-left, pickup top-right, delivery bottom-right.
    grid = [['.' for _ in range(N)] for _ in range(N)]
    grid[N - 1][0] = 'S'
    grid[0][N - 1] = 'P'
    grid[N - 1][N - 1] = 'D'
    return {'grid': grid}


def snake(rng):
    # Walls on every odd row with one gap, alternating sides, so the first leg zigzags down the grid.
    grid = [['.' for _ in range(N)] for _ in range(N)]
    for row in range(1, N - 2, 2):
        gap = N - 1 if (row // 2) % 2 == 0 else 0
        for col in range(N):
            if col != gap:
                grid[row][col] = '#'
    grid[0][0] = 'S'
    grid[N - 2][N - 1] = 'P'
    grid[N - 1][N - 1] = 'D'
    return {'grid': grid}
