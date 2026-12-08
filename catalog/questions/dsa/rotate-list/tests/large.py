"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_small(rng):
    # Short lists and small shifts, the everyday cases.
    length = rng.int(0, 12)
    return {"head": [rng.int(-100, 100) for _ in range(length)], "k": rng.int(0, 30)}


def random_max(rng):
    # The longest list, with a shift anywhere up to the limit.
    return {"head": [rng.int(-100, 100) for _ in range(N)], "k": rng.int(0, 2_000_000_000)}


def huge_shift_max(rng):
    # The longest list with a shift near the limit: a one-step-at-a-time rotation cannot finish.
    return {"head": [rng.int(-100, 100) for _ in range(N)], "k": 1_999_999_997}
