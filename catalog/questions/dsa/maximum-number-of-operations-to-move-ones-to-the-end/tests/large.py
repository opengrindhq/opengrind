"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def random_bits(rng):
    return {"s": "".join("1" if rng.int(0, 1) else "0" for _ in range(N))}


def alternating(rng):
    # Ones and zeros alternating all the way: every zero touches a one, so the answer is large.
    return {"s": "10" * (N // 2)}


def ones_then_zeros(rng):
    # Every one has to cross the same block of zeros, one at a time.
    return {"s": "1" * (N // 2) + "0" * (N // 2)}
