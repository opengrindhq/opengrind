"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_runs(rng):
    # 500 runs of random length starting at random places; some overlap, so values repeat.
    values = []
    for _ in range(500):
        start = rng.int(-10**9, 10**9 - 200)
        length = rng.int(1, 150)
        values.extend(start + k for k in range(length))
    rng.shuffle(values)
    return {"nums": values}


def one_long_run(rng):
    # One run of 100,000 values, in shuffled order.
    values = list(range(-50_000, 50_000))
    rng.shuffle(values)
    return {"nums": values}


def two_extreme_runs(rng):
    # Two runs of 50,000 values each, at the two ends of the allowed range.
    values = [10**9 - k for k in range(50_000)] + [-10**9 + k for k in range(50_000)]
    rng.shuffle(values)
    return {"nums": values}
