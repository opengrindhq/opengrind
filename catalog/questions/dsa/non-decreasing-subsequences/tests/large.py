"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 15


def random_fifteen(rng):
    return {"nums": [rng.int(-100, 100) for _ in range(N)]}


def all_top_fifteen(rng):
    # Every entry at the limit: one value, so every run is the same few lists.
    return {"nums": [100] * N}


def rising_fifteen(rng):
    # Fifteen different values in order: every run is a valid answer, so the output is as large as it gets.
    return {"nums": sorted(rng.sample(range(-100, 101), N))}
