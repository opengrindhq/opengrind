"""Generators for the random hidden tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_bits(rng):
    return {"s": "".join(str(rng.int(0, 1)) for _ in range(20))}


def sparse_bits(rng):
    # Mostly zeros with exactly two ones.
    chars = ['0'] * 20
    for i in rng.sample(list(range(20)), 2):
        chars[i] = '1'
    return {"s": "".join(chars)}
