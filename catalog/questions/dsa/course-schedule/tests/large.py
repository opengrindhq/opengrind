"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def chain_large(rng):
    # Course i needs course i - 1: one chain through all 2000 courses.
    return {"num_courses": 2000, "prerequisites": [[i, i - 1] for i in range(1, 2000)]}


def random_dag(rng):
    # 5000 distinct pairs where the course needs a lower-numbered course, so no loop is possible.
    chosen = {}
    while len(chosen) < 5000:
        a = rng.int(1, 1999)
        b = rng.int(0, a - 1)
        chosen[(a, b)] = True
    pairs = [[a, b] for (a, b) in chosen]
    rng.shuffle(pairs)
    return {"num_courses": 2000, "prerequisites": pairs}


def random_cycle(rng):
    # The chain from chain_large, plus random lower-pointing pairs, plus one pair that closes a loop.
    chosen = {}
    for i in range(1, 2000):
        chosen[(i, i - 1)] = True
    while len(chosen) < 4999:
        a = rng.int(1, 1999)
        b = rng.int(0, a - 1)
        chosen[(a, b)] = True
    chosen[(0, 1999)] = True
    pairs = [[a, b] for (a, b) in chosen]
    rng.shuffle(pairs)
    return {"num_courses": 2000, "prerequisites": pairs}
