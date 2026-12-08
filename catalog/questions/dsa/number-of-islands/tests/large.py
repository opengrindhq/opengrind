"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 300


def all_land(rng):
    # The whole map is land: one island that reaches every cell.
    return {"grid": [["1"] * N for _ in range(N)]}


def checker_board(rng):
    # Land only where row and column have the same parity, so no two land cells touch side to side.
    return {"grid": [["1" if (r + c) % 2 == 0 else "0" for c in range(N)] for r in range(N)]}


def random_map(rng):
    return {"grid": [[str(rng.int(0, 1)) for _ in range(N)] for _ in range(N)]}
