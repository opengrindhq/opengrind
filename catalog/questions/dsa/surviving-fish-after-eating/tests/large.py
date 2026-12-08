"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_fish(rng):
    return {"fishes": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def rising_fish(rng):
    # Every fish is bigger than the one before, so nothing is eaten.
    return {"fishes": [i * 10_000 + 1 for i in range(N)]}


def falling_fish(rng):
    # Every fish is smaller than the one before, so each one is eaten by the first fish.
    return {"fishes": [1_000_000_000 - i * 10_000 for i in range(N)]}


def equal_fish(rng):
    # Equal sizes never eat each other, so every fish survives.
    return {"fishes": [1_000_000_000] * N}
