"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_packages(rng):
    # Half the sizes are on offer, and the top size too, so most packages waste some space.
    packages = [rng.int(1, 100_000) for _ in range(N)]
    pool = list(range(1, 100_000))
    return {"packages": packages, "boxes": [rng.sample(pool, N // 2) + [100_000]]}


def random_suppliers(rng):
    # Every supplier has the top size, so each one can hold every package.
    pool = list(range(1, 100_000))
    boxes = [rng.sample(pool, 99) + [100_000] for _ in range(1000)]
    packages = [rng.int(1, 100_000) for _ in range(N)]
    return {"packages": packages, "boxes": boxes}


def random_small(rng):
    packages = [rng.int(1, 10) for _ in range(N)]
    pool = list(range(1, 100_000))
    return {"packages": packages, "boxes": [rng.sample(pool, 20) + [100_000]]}


def all_small(rng):
    # Every package wastes 99,999, so the total passes the modulus.
    return {"packages": [1] * N, "boxes": [[100_000]]}


def mod_order(rng):
    # Two suppliers whose true totals are both past the modulus. The cheaper one has the larger remainder.
    return {"packages": [1] * N, "boxes": [[100_000], [60_000]]}
