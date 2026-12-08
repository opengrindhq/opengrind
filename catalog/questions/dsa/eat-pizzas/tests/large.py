"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 200_000


def all_max(rng):
    # Every pizza at the limit, so the total gain is about 5 * 10^9: more than a 32-bit integer holds.
    return {"pizzas": [100_000] * N}


def random_weights(rng):
    return {"pizzas": [rng.int(1, 100_000) for _ in range(N)]}


def ramp(rng):
    # Weights climb evenly from 1 to the limit, in order.
    return {"pizzas": [1 + i * 100_000 // N for i in range(N)]}
