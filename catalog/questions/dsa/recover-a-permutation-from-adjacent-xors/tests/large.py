"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments. Expected outputs are computed by the build, never written here."""


def _encoded(perm):
    return [perm[i] ^ perm[i + 1] for i in range(len(perm) - 1)]


def random_max(rng):
    perm = list(range(1, 100000))
    rng.shuffle(perm)
    return {"encoded": _encoded(perm)}


def first_is_largest(rng):
    rest = list(range(1, 99999))
    rng.shuffle(rest)
    return {"encoded": _encoded([99999] + rest)}


def mid_random(rng):
    n = 2 * rng.int(20000, 40000) + 1
    perm = list(range(1, n + 1))
    rng.shuffle(perm)
    return {"encoded": _encoded(perm)}
