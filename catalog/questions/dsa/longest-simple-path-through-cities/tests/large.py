"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_routes(rng):
    pairs = [[a, b] for a in range(10) for b in range(10) if a != b]
    routes = rng.sample(pairs, rng.int(30, 60))
    return {"cities": 10, "routes": routes, "start": rng.int(0, 4), "goal": rng.int(5, 9)}


def forward_shuffled(rng):
    # Every route goes to a higher-numbered city, listed in random order.
    pairs = [[a, b] for a in range(10) for b in range(a + 1, 10)]
    rng.shuffle(pairs)
    return {"cities": 10, "routes": pairs, "start": 0, "goal": 9}


def all_routes(rng):
    # Every one-way route between every pair of cities, in random order: the most routes possible.
    pairs = [[a, b] for a in range(10) for b in range(10) if a != b]
    rng.shuffle(pairs)
    return {"cities": 10, "routes": pairs, "start": 0, "goal": 9}
