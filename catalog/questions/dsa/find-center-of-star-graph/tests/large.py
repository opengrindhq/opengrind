"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_star(rng):
    n = 100_000
    center = rng.int(1, n)
    edges = []
    for leaf in range(1, n + 1):
        if leaf != center:
            edges.append([center, leaf] if rng.int(0, 1) == 0 else [leaf, center])
    rng.shuffle(edges)
    return {"edges": edges}


def last_center_star(rng):
    n = 100_000
    edges = []
    for leaf in range(1, n):
        edges.append([leaf, n] if rng.int(0, 1) == 0 else [n, leaf])
    rng.shuffle(edges)
    return {"edges": edges}


def mid_star(rng):
    n = rng.int(50, 2000)
    center = rng.int(1, n)
    edges = []
    for leaf in range(1, n + 1):
        if leaf != center:
            edges.append([center, leaf] if rng.int(0, 1) == 0 else [leaf, center])
    rng.shuffle(edges)
    return {"edges": edges}
