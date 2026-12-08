"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    arr = []
    for _ in range(N):
        v = rng.int(1, 1_000_000_000)
        if rng.int(0, 1) == 1:
            v = -v
        arr.append(v)
    return {"arr": arr}


def dense_row(rng):
    # Small magnitudes with random signs: many values repeat and many pairs match.
    arr = []
    for _ in range(N):
        v = rng.int(1, 40)
        if rng.int(0, 1) == 1:
            v = -v
        arr.append(v)
    return {"arr": arr}


def overflow_row(rng):
    # Half copies of 7 and half copies of -7: 50,000 times 50,000 pairs, more than a 32-bit integer holds.
    arr = [7] * 50_000 + [-7] * 50_000
    rng.shuffle(arr)
    return {"arr": arr}
