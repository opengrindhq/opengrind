N = 1000


def random_full(rng):
    # Random values across the whole range, with a random number to remove.
    return {"values": sorted([rng.int(1, 1_000_000) for _ in range(N)]), "k": rng.int(0, N - 2)}


def top_range(rng):
    # Every value near the top of the range, so the gaps are small and the values hit the limit.
    return {"values": sorted([rng.int(999_000, 1_000_000) for _ in range(N)]), "k": rng.int(0, 500)}


def keep_two(rng):
    # Remove all but two values: the answer is the closest pair of values.
    return {"values": sorted([rng.int(1, 1_000_000) for _ in range(N)]), "k": N - 2}
