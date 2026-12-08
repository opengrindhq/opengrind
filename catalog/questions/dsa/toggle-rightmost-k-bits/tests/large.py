# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def large_max(rng):
    # Near the largest n, with k at its limit so the mask covers all 31 bits.
    return {'n': 999_999_000 + rng.int(1, 999), 'k': 31}


def large_random(rng):
    return {'n': rng.int(2, 999_000_000), 'k': rng.int(2, 30)}


def large_mid(rng):
    return {'n': rng.int(500_000_000, 990_000_000), 'k': rng.int(20, 30)}
