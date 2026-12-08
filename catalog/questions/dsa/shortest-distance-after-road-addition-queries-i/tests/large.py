"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_roads(rng):
    # Random new roads, each one skipping at least one city, none repeated.
    pool = [(u, v) for u in range(N) for v in range(u + 2, N)]
    return {"n": N, "queries": [[u, v] for u, v in rng.sample(pool, 500)]}


def zero_fan(rng):
    # Every new road leaves city 0, so the answer drops as roads arrive; the order is shuffled.
    queries = [[0, v] for v in range(2, N)]
    rng.shuffle(queries)
    return {"n": N, "queries": queries}


def backward_chain(rng):
    # Roads that skip one city, added from the far end back toward city 0.
    return {"n": N, "queries": [[i, i + 2] for i in range(N - 3, -1, -1)]}
