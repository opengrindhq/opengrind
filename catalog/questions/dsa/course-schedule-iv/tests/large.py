"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def _query(rng, n):
    # A random pair of different course numbers from 0 to n - 1.
    u = rng.int(0, n - 1)
    v = rng.int(0, n - 2)
    return [u, v + 1 if v >= u else v]


def long_chain(rng):
    prerequisites = [[i, i + 1] for i in range(99)]
    queries = [_query(rng, 100) for _ in range(10_000)]
    return {"num_courses": 100, "prerequisites": prerequisites, "queries": queries}


def dense_random(rng):
    # The pairs follow one hidden order, so there are no cycles.
    order = list(range(100))
    rng.shuffle(order)
    pairs = [[order[i], order[j]] for i in range(100) for j in range(i + 1, 100)]
    prerequisites = rng.sample(pairs, 2_000)
    queries = [_query(rng, 100) for _ in range(10_000)]
    return {"num_courses": 100, "prerequisites": prerequisites, "queries": queries}


def complete_order(rng):
    prerequisites = [[i, j] for i in range(100) for j in range(i + 1, 100)]
    queries = [_query(rng, 100) for _ in range(10_000)]
    return {"num_courses": 100, "prerequisites": prerequisites, "queries": queries}
