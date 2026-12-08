# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

N = 100_000
MAXV = 100_000


def permutation_row(rng):
    # Every position from 1 to 100,000 gets exactly one leaf, in shuffled order.
    a = list(range(1, MAXV + 1))
    rng.shuffle(a)
    return {"leaves": a, "target": MAXV}


def no_full_cover(rng):
    # Position 1 never gets a leaf, so the answer is -1.
    return {"leaves": [rng.int(2, MAXV) for _ in range(N)], "target": MAXV}


def random_row(rng):
    return {"leaves": [rng.int(1, MAXV) for _ in range(N)], "target": 1_000}
