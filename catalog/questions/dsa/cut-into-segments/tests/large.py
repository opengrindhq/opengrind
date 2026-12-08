# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_cut(rng):
    n = 10_000
    return {"n": n, "x": rng.int(1, n), "y": rng.int(1, n), "z": rng.int(1, n)}


def odd_cut(rng):
    # An odd rod needs an odd piece, so the answer mixes one 3 or 5 with many 2s.
    return {"n": 9_999, "x": 2, "y": 3, "z": 5}


def full_cut(rng):
    # A piece of length 1 fills any rod, so the answer is the full 10,000 pieces.
    return {"n": 10_000, "x": 9_999, "y": 10_000, "z": 1}
