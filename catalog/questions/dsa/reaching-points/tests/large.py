"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**9


def walk_reachable(rng):
    # Start small and make random moves until the next one would pass the limit: the target is reachable.
    x, y = rng.int(1, 5), rng.int(1, 5)
    sx, sy = x, y
    while x + y <= LIMIT:
        if rng.int(0, 1) == 0:
            x += y
        else:
            y += x
    return {"sx": sx, "sy": sy, "tx": x, "ty": y}


def far_pair(rng):
    # A small start and a target close to the limit: most of these are unreachable.
    return {
        "sx": rng.int(1, 1000),
        "sy": rng.int(1, 1000),
        "tx": rng.int(LIMIT - 10**6, LIMIT),
        "ty": rng.int(LIMIT - 10**6, LIMIT),
    }


def long_way(rng):
    # Only the first coordinate has to climb to about 10^9, in steps of 2: about 5 x 10^8 single undos.
    return {"sx": 1, "sy": 2, "tx": LIMIT - rng.int(0, 9), "ty": 2}
