"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_arrays(rng):
    # 1000 sorted arrays of 100 random values each: 100,000 values in total.
    arrays = [sorted([rng.int(-10**9, 10**9) for _ in range(100)]) for _ in range(1_000)]
    return {"arrays": arrays, "k": rng.int(1, 100_000)}


def skewed_arrays(rng):
    # One long sorted array of 99,001 values plus 999 single values: 100,000 values in total.
    long_run = sorted([rng.int(-10**9, 10**9) for _ in range(99_001)])
    arrays = [long_run] + [[rng.int(-10**9, 10**9)] for _ in range(999)]
    rng.shuffle(arrays)
    return {"arrays": arrays, "k": rng.int(1, 100_000)}


def full_grid(rng):
    # Every value at the limit, so every answer is 10,000.
    return {"arrays": [[10_000] * 100 for _ in range(1_000)], "k": rng.int(1, 100_000)}
