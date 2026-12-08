"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"damage": [rng.int(0, 10_000) for _ in range(N)], "armor": rng.int(0, 10_000)}


def rising_row(rng):
    # Damage climbs steadily from 0 to just under 10,000, with a small armor.
    return {"damage": [i * 10_000 // N for i in range(N)], "armor": 7}


def full_row(rng):
    # Every level at the limit, with the armor at the limit too.
    return {"damage": [10_000] * N, "armor": 10_000}
