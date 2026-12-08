"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_short(rng):
    length = rng.int(3, 12)
    bits = "".join("1" if rng.int(0, 1) else "0" for _ in range(length))
    return {"s": bits, "k": rng.int(1, length)}


def random_max(rng):
    bits = "".join("1" if rng.int(0, 1) else "0" for _ in range(N))
    return {"s": bits, "k": rng.int(1, N)}


def all_ones_max(rng):
    # Every substring is all ones, so each has zero zeros: all 1,275 substrings count.
    return {"s": "1" * N, "k": 1}


def half_split_max(rng):
    # Zeros first, then ones, at the length limit.
    return {"s": "0" * 25 + "1" * 25, "k": 12}
