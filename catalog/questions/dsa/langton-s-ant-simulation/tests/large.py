"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 200


def random_big(rng):
    mat = [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]
    return {"mat": mat, "start_row": rng.int(0, N - 1), "start_col": rng.int(0, N - 1), "moves": 100000}


def all_ones_big(rng):
    mat = [[1] * N for _ in range(N)]
    return {"mat": mat, "start_row": 100, "start_col": 100, "moves": 100000}


def all_zeros_big(rng):
    mat = [[0] * N for _ in range(N)]
    return {"mat": mat, "start_row": 100, "start_col": 99, "moves": 100000}
