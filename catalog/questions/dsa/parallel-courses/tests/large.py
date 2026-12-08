"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def chain(rng):
    # Course i must come before course i + 1, so the courses take one semester each.
    return {"n": N, "relations": [[i, i + 1] for i in range(1, N)]}


def random_dag(rng):
    # Course labels are shuffled. Each relation runs from an earlier position to a later one in that
    # shuffled order, so the relations never form a loop.
    order = list(range(1, N + 1))
    rng.shuffle(order)
    pairs = set()
    while len(pairs) < 10_000:
        a = rng.int(0, N - 2)
        b = rng.int(a + 1, N - 1)
        pairs.add((order[a], order[b]))
    return {"n": N, "relations": [[a, b] for a, b in sorted(pairs)]}


def ring(rng):
    # The chain from `chain`, plus one relation that closes it into a loop.
    relations = [[i, i + 1] for i in range(1, N)]
    relations.append([N, 1])
    return {"n": N, "relations": relations}
