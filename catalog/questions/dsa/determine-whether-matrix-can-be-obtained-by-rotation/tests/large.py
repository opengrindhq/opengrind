"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10


def random_turn(rng):
    # A random grid, turned a random number of quarter turns. Half the time one cell of the target is
    # flipped, so the answer is sometimes no.
    mat = [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]
    current = mat
    for _ in range(rng.int(0, 3)):
        current = [[current[N - 1 - j][i] for j in range(N)] for i in range(N)]
    target = [row[:] for row in current]
    if rng.int(0, 1) == 1:
        i = rng.int(0, N - 1)
        j = rng.int(0, N - 1)
        target[i][j] = 1 - target[i][j]
    return {"mat": mat, "target": target}


def all_zero(rng):
    # The grid with no 1s at all, at full size.
    return {"mat": [[0] * N for _ in range(N)], "target": [[0] * N for _ in range(N)]}
