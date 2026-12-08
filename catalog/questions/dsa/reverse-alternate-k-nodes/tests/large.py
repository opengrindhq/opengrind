N = 50_000


def random_mix(rng):
    # Random values across the full range, with a small k: many short blocks.
    return {"head": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "k": rng.int(2, 40)}


def ascending_wide(rng):
    # Values rise steadily; k is large, so there are only a few blocks.
    return {"head": [i * 2 - 50_000 for i in range(N)], "k": 20_000}


def random_wide_k(rng):
    # Random values with a large k, so the blocks are long.
    return {"head": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "k": rng.int(1_000, 25_000)}
