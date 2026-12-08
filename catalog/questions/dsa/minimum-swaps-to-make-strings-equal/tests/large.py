"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def _flipped(rng, count):
    s1 = ["xy"[rng.int(0, 1)] for _ in range(N)]
    s2 = list(s1)
    for i in rng.sample(range(N), count):
        s2[i] = "y" if s2[i] == "x" else "x"
    return {"s1": "".join(s1), "s2": "".join(s2)}


def random_pairs(rng):
    # An even number of positions differ, so the strings can be made equal.
    return _flipped(rng, 2 * rng.int(1, 300))


def odd_pairs(rng):
    # An odd number of positions differ, so no swap sequence can make them equal.
    return _flipped(rng, 2 * rng.int(1, 300) - 1)


def opposite_pairs(rng):
    return {"s1": "x" * N, "s2": "y" * N}
