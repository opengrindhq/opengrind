"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_row(rng):
    return {"nums": [rng.int(0, 3) for _ in range(N)]}


def staircase_no_answer(rng):
    # Position i can jump exactly to N - 2, which is a 0, so the last position is never reached.
    return {"nums": [N - 2 - i for i in range(N - 2)] + [0, 0]}


def big_values_row(rng):
    return {"nums": [rng.int(0, 100_000) for _ in range(N)]}
