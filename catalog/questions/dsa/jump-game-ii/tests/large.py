"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_mid(rng):
    # Sixty cells of short jumps. Every cell but the last can step forward, so the end is reachable.
    return {"nums": [rng.int(1, 3) for _ in range(59)] + [0]}


def random_max(rng):
    # Every cell can step forward at least once, so the end is always reachable.
    return {"nums": [rng.int(1, 1000) for _ in range(N)]}


def ones_max(rng):
    return {"nums": [1] * N}


def thousand_max(rng):
    return {"nums": [1000] * N}


def steps_max(rng):
    # Jumps of one to three from every cell but the last, which is the end.
    return {"nums": [rng.int(1, 3) for _ in range(N - 1)] + [0]}
