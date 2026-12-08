"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(0, N - 1) for _ in range(N)]}


def rising_values(rng):
    # Entry i holds value i, so each value is as large as its position allows.
    return {"nums": [i for i in range(N)]}


def top_values(rng):
    # Every entry holds the largest allowed value, so each rotation scores the same and the answer is 0.
    return {"nums": [N - 1] * N}
