"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def large_mixed(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    is_normal = [rng.int(0, 1) == 1 for _ in range(N)]
    return {"s": s, "is_normal": is_normal, "k": rng.int(0, 2000)}


def large_rare(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    is_normal = [rng.int(0, 999) == 0 for _ in range(N)]
    return {"s": s, "is_normal": is_normal, "k": 3}


def large_all_normal(rng):
    # Every character normal and k at its limit: the whole string fits.
    return {"s": "z" * N, "is_normal": [True] * N, "k": 100_000}
