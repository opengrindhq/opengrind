"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_plants(rng):
    # Random needs up to 10^6, and random cans from the largest need up to 10^9.
    plants = [rng.int(1, 1_000_000) for _ in range(N)]
    return {"plants": plants, "capacity_a": rng.int(1_000_000, 1_000_000_000), "capacity_b": rng.int(1_000_000, 1_000_000_000)}


def equal_needs(rng):
    # Every plant needs the whole of a 10^6 can, so each person refills after almost every plant.
    return {"plants": [1_000_000] * N, "capacity_a": 1_000_000, "capacity_b": 1_000_000}


def big_cans(rng):
    # Needs up to 10^6 with Ann's can just enough for the largest, and Ben's can at the top of its range.
    plants = [rng.int(1, 1_000_000) for _ in range(N)]
    return {"plants": plants, "capacity_a": 1_000_000, "capacity_b": 1_000_000_000}
