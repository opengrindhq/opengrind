"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_big(rng):
    # Random values across the full range, with a random change.
    return {"nums": [rng.int(-100_000, 100_000) for _ in range(N)], "k": rng.int(-100_000, 100_000)}


def all_zero(rng):
    # Every split point works before any change, so the answer is the number of split points.
    return {"nums": [0] * N, "k": -100_000}


def alternating(rng):
    # One and minus one in turn: half the split points work, and the change can't beat that.
    return {"nums": [1 if i % 2 == 0 else -1 for i in range(N)], "k": 7}
