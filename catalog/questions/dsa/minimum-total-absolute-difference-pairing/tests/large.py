# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_pairs(rng):
    first = [rng.int(0, 1_000_000_000) for _ in range(N)]
    second = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"first": first, "second": second}


def max_values(rng):
    # Every first-list value at the limit; the second list is random, so the pairing still matters.
    second = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"first": [1_000_000_000] * N, "second": second}


def reversed_pairs(rng):
    # First list descending, second list ascending: the given order is far from the best pairing.
    first = [1_000_000_000 - i * 10_000 for i in range(N)]
    second = [i * 10_000 for i in range(N)]
    return {"first": first, "second": second}
