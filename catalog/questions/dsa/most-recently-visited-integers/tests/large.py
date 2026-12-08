"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def mixed_stream(rng):
    return {"nums": [-1 if rng.int(0, 2) == 0 else rng.int(1, 100) for _ in range(N)]}


def dash_tail(rng):
    # Thirty positives, then a long run of -1s that outlasts the list of positives.
    head = [rng.int(1, 100) for _ in range(30)]
    return {"nums": head + [-1] * 70}


def alternating_stream(rng):
    return {"nums": [-1 if i % 2 == 1 else rng.int(1, 100) for i in range(N)]}
