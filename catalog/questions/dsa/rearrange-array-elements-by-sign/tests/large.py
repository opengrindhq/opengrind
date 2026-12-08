"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

H = 100_000  # half of the largest list: equal positives and negatives


def balanced_random(rng):
    values = [rng.int(1, 100_000) for _ in range(H)] + [-rng.int(1, 100_000) for _ in range(H)]
    rng.shuffle(values)
    return {"nums": values}


def mirrored_order(rng):
    # Negatives come first in the input, then positives, each run in ascending order.
    return {"nums": [-(H - i) for i in range(H)] + [i + 1 for i in range(H)]}


def big_block(rng):
    # Every value at the limit: all positives first, then all negatives.
    return {"nums": [100_000] * H + [-100_000] * H}
