# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

def random_batch(rng):
    return {'strings': [''.join([chr(97 + rng.int(0, 25)) for _ in range(1000)]) for _ in range(5000)]}

def ab_batch(rng):
    return {'strings': [''.join([chr(97 + rng.int(0, 1)) for _ in range(1000)]) for _ in range(5000)]}

def long_word(rng):
    return {'strings': [''.join([chr(97 + rng.int(0, 25)) for _ in range(1000)])]}
