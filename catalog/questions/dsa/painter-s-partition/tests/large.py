"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def random_boards(rng):
    boards = [rng.int(1, 1000000) for _ in range(N)]
    return {"painters": rng.int(1, 1000), "boards": boards, "unit_time": rng.int(1, 1000000)}


def equal_boards(rng):
    return {"painters": 1000, "boards": [1000000] * N, "unit_time": 1000000}


def one_painter(rng):
    boards = [rng.int(1, 1000000) for _ in range(N)]
    return {"painters": 1, "boards": boards, "unit_time": 1000000}
