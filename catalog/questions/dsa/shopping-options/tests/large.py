"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 300


def random_full(rng):
    return {
        "pants": [rng.int(0, 10_000) for _ in range(N)],
        "shirts": [rng.int(0, 10_000) for _ in range(N)],
        "shoes": [rng.int(0, 10_000) for _ in range(N)],
        "skirts": [rng.int(0, 10_000) for _ in range(N)],
        "budget": rng.int(1, 100_000),
    }


def all_max(rng):
    # Every price at the limit and a budget that covers them all: the largest possible count.
    top = [10_000] * N
    return {"pants": list(top), "shirts": list(top), "shoes": list(top), "skirts": list(top), "budget": 100_000}


def sloped_full(rng):
    # Each list climbs from 0 towards 10,000, and the budget cuts through the middle of the pairs.
    rising = [i * 10_000 // N for i in range(N)]
    return {"pants": rising, "shirts": list(rising), "shoes": list(rising), "skirts": list(reversed(rising)), "budget": 20_000}
