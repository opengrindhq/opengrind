"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_bits(rng):
    bits = ["1" if rng.int(0, 1) else "0" for _ in range(N)]
    bits[rng.int(0, N - 1)] = "1"
    return {"s": "".join(bits)}


def lone_one(rng):
    # A single 1 in a long run of zeros, at a random spot.
    bits = ["0"] * N
    bits[rng.int(0, N - 1)] = "1"
    return {"s": "".join(bits)}


def dense(rng):
    # Almost all 1s, with three 0s shuffled in.
    bits = ["1"] * (N - 3) + ["0"] * 3
    rng.shuffle(bits)
    return {"s": "".join(bits)}
