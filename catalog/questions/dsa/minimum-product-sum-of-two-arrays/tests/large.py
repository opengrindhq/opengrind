# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def overflow_small(rng):
    # Just enough pairs at the value limit for the total to pass a 32-bit int.
    return {"a": [10_000] * 25, "b": [10_000] * 25}


def random_big(rng):
    a = [rng.int(0, 10_000) for _ in range(N)]
    b = [rng.int(0, 10_000) for _ in range(N)]
    return {"a": a, "b": b}


def rising_big(rng):
    # Both arrays rise, so the given pairing puts big with big and every value has to move.
    a = [i * 10_000 // N for i in range(N)]
    b = [(i * 7_919) % 10_001 for i in range(N)]
    b.sort()
    return {"a": a, "b": b}


def full_big(rng):
    return {"a": [10_000] * N, "b": [10_000] * N}
