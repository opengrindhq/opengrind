"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 30


def random_pairs(rng):
    # The largest row, merged two piles at a time.
    return {"stones": [rng.int(1, 100) for _ in range(N)], "k": 2}


def full_row(rng):
    # Every pile at the limit, merged in one move of all 30 piles.
    return {"stones": [100] * N, "k": N}
