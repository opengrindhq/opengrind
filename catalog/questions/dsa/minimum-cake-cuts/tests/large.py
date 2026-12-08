"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_split(rng):
    return {"cakes": rng.int(1, 1_000_000_000), "people": rng.int(1, 1_000_000_000)}


def shared_factor(rng):
    # Both counts share a factor k, so the answer depends on it.
    k = rng.int(2, 10_000)
    return {"cakes": k * rng.int(1, 100_000), "people": k * rng.int(1, 100_000)}


def coprime_pair(rng):
    return {"cakes": rng.int(500_000_000, 1_000_000_000), "people": rng.int(500_000_000, 1_000_000_000)}
