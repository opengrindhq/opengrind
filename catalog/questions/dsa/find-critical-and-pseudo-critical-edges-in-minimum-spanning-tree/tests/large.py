"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

VERTICES = 100
EDGE_COUNT = 200


def _graph(rng, weight):
    # A path through every vertex keeps the graph connected; random extra edges fill it up to 200.
    pairs = set()
    edges = []
    for i in range(VERTICES - 1):
        pairs.add((i, i + 1))
        edges.append([i, i + 1, weight(rng)])
    while len(edges) < EDGE_COUNT:
        a = rng.int(0, VERTICES - 2)
        b = rng.int(a + 1, VERTICES - 1)
        if (a, b) not in pairs:
            pairs.add((a, b))
            edges.append([a, b, weight(rng)])
    rng.shuffle(edges)
    return {"n": VERTICES, "edges": edges}


def _random_weight(rng):
    return rng.int(1, 1000)


def _extreme_weight(rng):
    return 1 if rng.int(0, 1) == 0 else 1000


def _same_weight(rng):
    return 1000


def dense_random(rng):
    return _graph(rng, _random_weight)


def all_equal(rng):
    return _graph(rng, _same_weight)


def extreme_weights(rng):
    return _graph(rng, _extreme_weight)
