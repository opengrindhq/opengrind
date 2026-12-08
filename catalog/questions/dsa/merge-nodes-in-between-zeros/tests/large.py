"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_long(rng):
    nodes = [0]
    while len(nodes) < 199990:
        for _ in range(rng.int(1, 6)):
            nodes.append(rng.int(1, 1000))
        nodes.append(0)
    return {"head": nodes}


def alternating_long(rng):
    # Every group holds one value, so the answer has about 100,000 nodes.
    nodes = [0]
    for _ in range(99999):
        nodes.append(rng.int(1, 1000))
        nodes.append(0)
    return {"head": nodes}


def top_values_long(rng):
    # Every value sits at the limit, and every group has three of them.
    nodes = [0]
    for _ in range(49999):
        nodes += [1000, 1000, 1000, 0]
    return {"head": nodes}
