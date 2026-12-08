"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 250


def random_grid(rng):
    # Every cell at random across the whole range, so the count of negatives is anyone's guess.
    return {"matrix": [[rng.int(-100_000, 100_000) for _ in range(N)] for _ in range(N)]}


def all_negative(rng):
    # Every cell at the lowest limit: an even count of 62,500 negatives, and a total that overflows 32 bits.
    return {"matrix": [[-100_000] * N for _ in range(N)]}


def one_negative(rng):
    # Positive cells everywhere except one, so exactly one cell has to stay negative.
    matrix = [[rng.int(1, 100_000) for _ in range(N)] for _ in range(N)]
    r = rng.int(0, N - 1)
    c = rng.int(0, N - 1)
    matrix[r][c] = -matrix[r][c]
    return {"matrix": matrix}
