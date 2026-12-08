"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

# A road between cities u < v is stored as the key u * 1001 + v, so distinct keys are distinct roads.


def _roads(rng, keys, count, cost):
    picked = rng.sample(keys, count)
    return [[k // 1001, k % 1001, cost(rng)] for k in picked]


def random_roads(rng):
    keys = [u * 1001 + v for u in range(1, 1001) for v in range(u + 1, 1001)]
    return {"n": 1000, "edges": _roads(rng, keys, 200000, lambda r: r.int(1, 10**6))}


def cut_off_city(rng):
    # City 1000 is never used, so the cities cannot all be connected.
    keys = [u * 1001 + v for u in range(1, 1000) for v in range(u + 1, 1000)]
    return {"n": 1000, "edges": _roads(rng, keys, 200000, lambda r: r.int(1, 10**6))}


def equal_roads(rng):
    keys = [u * 1001 + v for u in range(1, 1001) for v in range(u + 1, 1001)]
    return {"n": 1000, "edges": _roads(rng, keys, 200000, lambda r: 10**6)}
