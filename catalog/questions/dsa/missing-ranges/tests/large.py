"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LOW = -1_000_000_000
HIGH = 1_000_000_000
N = 100


def sparse_large(rng):
    nums = sorted(rng.sample(range(LOW, HIGH + 1), N))
    return {"nums": nums, "lower": LOW, "upper": HIGH}


def block_large(rng):
    start = rng.int(10_000, 500_000)
    nums = list(range(start, start + N))
    return {"nums": nums, "lower": 0, "upper": 1_000_000}


def spaced_large(rng):
    # Evenly spaced, so every gap is the same size and the answer has about a hundred ranges.
    step = (HIGH - LOW) // (N + 1)
    nums = [LOW + step * (i + 1) for i in range(N)]
    return {"nums": nums, "lower": LOW, "upper": HIGH}
