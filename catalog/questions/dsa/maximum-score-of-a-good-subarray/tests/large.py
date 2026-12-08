"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(1, 20_000) for _ in range(N)], "k": rng.int(0, N - 1)}


def ramp_row(rng):
    # Values rise steadily from 1 to 20,000, so the best window is wide and sits to the right of the middle.
    return {"nums": [1 + i * 20_000 // N for i in range(N)], "k": N // 2}


def flat_top(rng):
    # Every value at the limit, so the best window is the whole row and the answer is the largest possible.
    return {"nums": [20_000] * N, "k": rng.int(0, N - 1)}
