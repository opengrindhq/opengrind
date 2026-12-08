"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def wide_random(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def flat_ceiling(rng):
    # Every value sits within a span of 2, so every run counts: the answer is about 5 billion.
    return {"nums": [rng.int(500_000_000, 500_000_002) for _ in range(N)]}


def gentle_walk(rng):
    # A random walk with small steps: long runs often count, and the window keeps moving.
    value = 500_000_000
    nums = []
    for _ in range(N):
        value += rng.int(-2, 2)
        nums.append(value)
    return {"nums": nums}
