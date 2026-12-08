"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def laminar_roads(rng):
    # Cut the city range at random points, recursively. Every road joins two cut points of one cut, so no two roads cross.
    n = 100000
    roads = []
    pending = [(0, n - 1)]
    while pending:
        lo, hi = pending.pop()
        if hi - lo < 2:
            continue
        roads.append([lo, hi])
        mid = rng.int(lo + 1, hi - 1)
        pending.append((lo, mid))
        pending.append((mid, hi))
    rng.shuffle(roads)
    return {"n": n, "queries": roads[:100000]}


def nested_chain(rng):
    # Roads that wrap one another from the outside in: every road skips a deeper, smaller set of cities.
    roads = [[i, 99999 - i] for i in range(49999)]
    rng.shuffle(roads)
    return {"n": 100000, "queries": roads}


def touching_roads(rng):
    # Short roads that share their ends, so each one skips exactly one new city.
    roads = [[2 * i, 2 * i + 2] for i in range(49999)]
    rng.shuffle(roads)
    return {"n": 100000, "queries": roads}
