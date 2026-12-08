# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

def random_any(rng):
    return {'n': rng.int(1, 1_000_000_000)}

def random_big(rng):
    return {'n': rng.int(500_000_000, 1_000_000_000)}

def top_bits(rng):
    return {'n': rng.int(999_000_000, 1_000_000_000)}
