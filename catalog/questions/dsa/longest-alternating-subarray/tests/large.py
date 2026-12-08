"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_walk(rng):
    # Each step goes up or down by 1 at random, and the walk is kept inside the limits.
    value = rng.int(1, 10_000)
    nums = [value]
    for _ in range(N - 1):
        value = min(10_000, max(1, value + (1 if rng.int(0, 1) else -1)))
        nums.append(value)
    return {"nums": nums}


def long_zigzag(rng):
    # A run of 70 values that alternate 5000 and 5001, then a random tail.
    head = [5000 + (i % 2) for i in range(70)]
    tail = [rng.int(1, 10_000) for _ in range(N - 70)]
    return {"nums": head + tail}
