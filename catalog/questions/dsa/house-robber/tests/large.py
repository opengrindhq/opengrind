"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def all_top(rng):
    return {"nums": [400] * N}


def random_shops(rng):
    return {"nums": [rng.int(0, 400) for _ in range(N)]}


def alternating(rng):
    # Rich shops at every odd position, poor ones in between.
    return {"nums": [400 if i % 2 else 1 for i in range(N)]}


def sparse_shops(rng):
    # About half the shops are empty.
    return {"nums": [rng.int(0, 400) if rng.int(0, 1) else 0 for _ in range(N)]}
