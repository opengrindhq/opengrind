"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_large(rng):
    # Distinct pairs of cities, so no two roads join the same two cities.
    seen = set()
    roads = []
    while len(roads) < 50_000:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a == b:
            continue
        key = (min(a, b), max(a, b))
        if key in seen:
            continue
        seen.add(key)
        roads.append([a, b])
    return {"n": N, "roads": roads}


def star_large(rng):
    return {"n": N, "roads": [[0, c] for c in range(1, N)]}


def chain_large(rng):
    return {"n": N, "roads": [[c, c + 1] for c in range(N - 1)]}
