# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 200


def random_grid(rng):
    grid = []
    for i in range(N):
        row = []
        for j in range(N):
            if rng.int(0, 9) < 3:
                row.append(-1)
            else:
                row.append(rng.int(1, 10000))
        grid.append(row)
    return {"grid": grid}


def checkerboard(rng):
    # Every other cell is open at the limit, so each open cell is alone in its group.
    return {"grid": [[10000 if (i + j) % 2 == 0 else -1 for j in range(N)] for i in range(N)]}


def full_row(rng):
    # Every cell at the limit: one group holding everything.
    return {"grid": [[10000] * N for _ in range(N)]}


def random_small(rng):
    n = rng.int(3, 8)
    grid = []
    for i in range(n):
        row = []
        for j in range(n):
            if rng.int(0, 9) < 4:
                row.append(-1)
            else:
                row.append(rng.int(1, 50))
        grid.append(row)
    return {"grid": grid}
