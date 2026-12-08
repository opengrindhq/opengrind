"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"arr": [rng.int(1, 100_000) for _ in range(N)]}


def rising_row(rng):
    # Every value is different, so every target needs a full scan.
    return {"arr": [i + 1 for i in range(N)]}


def full_row(rng):
    # Every element already equal, at the limit.
    return {"arr": [100_000] * N}


def dominant_row(rng):
    # 60,000 copies of one value, the rest random.
    arr = [77] * 60_000 + [rng.int(1, 100_000) for _ in range(N - 60_000)]
    rng.shuffle(arr)
    return {"arr": arr}
