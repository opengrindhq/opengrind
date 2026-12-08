"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
TOP = 1_000_000_000


def random_values(rng):
    return {"nums": [rng.int(1, TOP) for _ in range(N)]}


def powers_mix(rng):
    # Each value is an odd base shifted left by k, so many of them can be halved again and again.
    out = []
    for _ in range(N):
        k = rng.int(0, 29)
        base = rng.int(1, TOP >> k)
        out.append(base << k)
    return {"nums": out}


def all_top(rng):
    return {"nums": [TOP] * N}
