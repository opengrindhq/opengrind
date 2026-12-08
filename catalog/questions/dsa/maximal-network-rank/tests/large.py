"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def complete_graph(rng):
    roads = [[a, b] for a in range(100) for b in range(a + 1, 100)]
    rng.shuffle(roads)
    return {"n": 100, "roads": roads}


def random_sparse(rng):
    pairs = [(a, b) for a in range(100) for b in range(a + 1, 100)]
    chosen = rng.sample(pairs, 1500)
    roads = []
    for a, b in chosen:
        roads.append([a, b] if rng.int(0, 1) == 0 else [b, a])
    return {"n": 100, "roads": roads}


def two_halves(rng):
    roads = []
    for offset in (0, 50):
        roads += [[offset + a, offset + b] for a in range(50) for b in range(a + 1, 50)]
    rng.shuffle(roads)
    return {"n": 100, "roads": roads}
