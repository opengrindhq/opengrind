"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_costs(rng):
    # Random costs on every row and column, with the start and home cells placed at random.
    return {
        "start_pos": [rng.int(0, N - 1), rng.int(0, N - 1)],
        "home_pos": [rng.int(0, N - 1), rng.int(0, N - 1)],
        "row_costs": [rng.int(0, 10_000) for _ in range(N)],
        "col_costs": [rng.int(0, 10_000) for _ in range(N)],
    }


def far_corner(rng):
    # Start in the top-left corner and home in the bottom-right, with every cost at the limit.
    return {
        "start_pos": [0, 0],
        "home_pos": [N - 1, N - 1],
        "row_costs": [10_000] * N,
        "col_costs": [10_000] * N,
    }
