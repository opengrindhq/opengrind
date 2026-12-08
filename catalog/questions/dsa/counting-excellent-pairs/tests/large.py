"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "k": rng.int(1, 60)}


def distinct_large(rng):
    # Every value is different, so nothing is dropped as a repeat.
    return {"nums": rng.sample(range(1, 200_001), N), "k": rng.int(14, 26)}


def repeats_large(rng):
    # Only 40 different values, so almost every entry repeats one already seen.
    return {"nums": [rng.int(1, 40) for _ in range(N)], "k": rng.int(1, 12)}
