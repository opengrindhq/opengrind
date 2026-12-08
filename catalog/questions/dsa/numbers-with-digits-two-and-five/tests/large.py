# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

def random_limit(rng):
    return {"limit": rng.int(1, 10_000_000_000_000_000)}


def top_limit(rng):
    # The largest allowed limit, where the most numbers qualify.
    return {"limit": 10_000_000_000_000_000}


def just_below_top(rng):
    # One above the largest 16-digit number made of 2s and 5s.
    return {"limit": 5_555_555_555_555_556}
