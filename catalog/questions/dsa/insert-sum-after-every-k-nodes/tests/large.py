"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 200_000


def large_random(rng):
    return {"head": [rng.int(-1000, 1000) for _ in range(N)], "k": rng.int(1, 1000)}


def large_k_one(rng):
    # Every node is its own group, so every node gets a copy after it.
    return {"head": [1000] * N, "k": 1}


def large_k_huge(rng):
    # K is larger than the list, so the whole list is one short final group.
    return {"head": [rng.int(-1000, 1000) for _ in range(N)], "k": 1_000_000}
