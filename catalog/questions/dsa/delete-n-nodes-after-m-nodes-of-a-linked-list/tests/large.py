"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

L = 10_000


def long_random(rng):
    # The longest allowed list, with random values and random m and n.
    return {"head": [rng.int(1, 1_000_000) for _ in range(L)], "m": rng.int(1, 1000), "n": rng.int(1, 1000)}


def long_keep_one(rng):
    # Keep one node, then remove a long run: many rounds, each cutting 1000 nodes.
    return {"head": [rng.int(1, 1_000_000) for _ in range(L)], "m": 1, "n": 1000}


def long_skip_one(rng):
    # Keep a long run, then remove one node: many rounds, each keeping 1000 nodes.
    return {"head": [rng.int(1, 1_000_000) for _ in range(L)], "m": 1000, "n": 1}
