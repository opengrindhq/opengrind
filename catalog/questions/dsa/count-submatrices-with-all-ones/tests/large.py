"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

SIZE = 150


def small_grid(rng):
    return {"mat": [[rng.int(0, 1) for _ in range(6)] for _ in range(5)]}


def one_row_full(rng):
    # A single row of 150 ones: every strip along it counts.
    return {"mat": [[1] * SIZE]}


def full_grid(rng):
    # Every cell is 1, so every rectangle of the grid counts.
    return {"mat": [[1] * SIZE for _ in range(SIZE)]}


def random_grid(rng):
    return {"mat": [[rng.int(0, 1) for _ in range(SIZE)] for _ in range(SIZE)]}


def stripes(rng):
    # Every row is all ones except one 0, and the gap moves seven columns on each row.
    return {"mat": [[0 if j == (i * 7) % SIZE else 1 for j in range(SIZE)] for i in range(SIZE)]}
