"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_full(rng):
    return {"cost": [[rng.int(0, 100) for _ in range(12)] for _ in range(12)]}


def full_max(rng):
    # Every link costs the limit: each point needs one link, so the answer is 12 links of 100.
    return {"cost": [[100] * 12 for _ in range(12)]}


def random_tall(rng):
    return {"cost": [[rng.int(0, 100) for _ in range(5)] for _ in range(12)]}
