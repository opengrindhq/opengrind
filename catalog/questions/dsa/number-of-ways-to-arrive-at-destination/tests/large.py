"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def chain_graph(rng):
    # Intersections in a single line, each road taking a billion minutes: one route, and a long walk to reach it.
    return {"n": N, "roads": [[i, i + 1, 1_000_000_000] for i in range(N - 1)]}


def layered_diamonds(rng):
    # Thirty layers. Each layer has two equal routes between its two ends, so there are 2 to the 30th fastest routes.
    roads = []
    for layer in range(30):
        a, b, c, d = 3 * layer, 3 * layer + 1, 3 * layer + 2, 3 * layer + 3
        roads += [[a, b, 1], [a, c, 1], [b, d, 1], [c, d, 1]]
    return {"n": 91, "roads": roads}


def dense_random(rng):
    # Every pair of intersections is joined, with times of 1 to 3 minutes, so many routes tie.
    roads = [[u, v, rng.int(1, 3)] for u in range(N) for v in range(u + 1, N)]
    rng.shuffle(roads)
    return {"n": N, "roads": roads}


def sparse_random(rng):
    # A random tree that reaches every intersection, plus 100 extra roads, with times up to a billion.
    roads = [[rng.int(0, i - 1), i, rng.int(1, 1_000_000_000)] for i in range(1, N)]
    seen = set()
    for u, v, _ in roads:
        seen.add((min(u, v), max(u, v)))
    extra = 0
    while extra < 100:
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        pair = (min(u, v), max(u, v))
        if u != v and pair not in seen:
            seen.add(pair)
            roads.append([u, v, rng.int(1, 1_000_000_000)])
            extra += 1
    rng.shuffle(roads)
    return {"n": N, "roads": roads}
