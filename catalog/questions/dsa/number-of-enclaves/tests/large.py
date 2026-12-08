"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_medium(rng):
    return {"grid": [[1 if rng.int(0, 99) < 40 else 0 for _ in range(30)] for _ in range(30)]}


def random_grid(rng):
    return {"grid": [[1 if rng.int(0, 99) < 50 else 0 for _ in range(500)] for _ in range(500)]}


def sealed_frame(rng):
    # Sea along the outer edge and land everywhere inside, so no land cell can reach the edge.
    return {"grid": [[1 if 0 < i < 499 and 0 < j < 499 else 0 for j in range(500)] for i in range(500)]}


def stripes(rng):
    # Land stripes on the odd rows, joined on the right by single cells on the even rows.
    # No land touches the outer edge, so every land cell is an enclave.
    grid = [[0] * 500 for _ in range(500)]
    for i in range(1, 498, 2):
        for j in range(1, 499):
            grid[i][j] = 1
    for i in range(2, 499, 2):
        grid[i][498] = 1
    return {"grid": grid}
