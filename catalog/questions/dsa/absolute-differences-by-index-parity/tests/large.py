# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 50_000


def large_random(rng):
    return {"arr": [rng.int(0, 100_000) for _ in range(N)]}


def large_zigzag(rng):
    # Within each group the values alternate between the limits.
    return {"arr": [100_000 if (i // 2) % 2 == 0 else 0 for i in range(N)]}


def large_rising(rng):
    return {"arr": [i * 100_000 // N for i in range(N)]}
