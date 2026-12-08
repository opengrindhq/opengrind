"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _random_dag(rng, n, m):
    # Each course gets a hidden rank. A pair always points from the later course to the earlier one,
    # so no loop can form.
    rank = list(range(n))
    rng.shuffle(rank)
    pairs = set()
    while len(pairs) < m:
        a, b = rng.int(0, n - 1), rng.int(0, n - 1)
        if rank[a] > rank[b]:
            pairs.add((a, b))
    return [list(p) for p in sorted(pairs)]


def random_small(rng):
    return {"num_courses": 12, "prerequisites": _random_dag(rng, 12, 16)}


def random_middle(rng):
    return {"num_courses": 300, "prerequisites": _random_dag(rng, 300, 900)}


def long_chain(rng):
    # Every course waits on the next one, so the order is forced and as deep as the limit allows.
    return {"num_courses": 2000, "prerequisites": [[i, i + 1] for i in range(1999)]}


def dense_dag(rng):
    return {"num_courses": 2000, "prerequisites": _random_dag(rng, 2000, 150000)}


def loop_at_end(rng):
    # A long chain that closes into a loop at its last course.
    return {"num_courses": 2000, "prerequisites": [[i, i + 1] for i in range(1999)] + [[1999, 0]]}
