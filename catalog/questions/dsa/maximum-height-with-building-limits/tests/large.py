"""Generators for the tests that need many values. Each takes the harness's seeded `rng` (catalog/schema/rng.py)
and returns the arguments by name. Expected outputs are computed by the build, never written here."""

BILLION = 1_000_000_000


def small_random(rng):
    n = rng.int(2, 60)
    restrictions = []
    for building in range(2, n + 1):
        if rng.int(0, 2) == 0:
            restrictions.append([building, rng.int(0, n)])
    rng.shuffle(restrictions)
    return {"n": n, "restrictions": restrictions}


def wide_random(rng):
    # One limit inside each stride of 9,999 buildings, so the ids never repeat.
    restrictions = [[2 + i * 9999 + rng.int(0, 9998), rng.int(0, BILLION)] for i in range(100_000)]
    rng.shuffle(restrictions)
    return {"n": BILLION, "restrictions": restrictions}


def dense_random(rng):
    n = 100_000
    restrictions = [[building, rng.int(0, BILLION)] for building in range(2, n + 1)]
    rng.shuffle(restrictions)
    return {"n": n, "restrictions": restrictions}


def tall_sparse(rng):
    restrictions = [[2 + i * 9999 + rng.int(0, 9998), BILLION] for i in range(100_000)]
    rng.shuffle(restrictions)
    return {"n": BILLION, "restrictions": restrictions}
