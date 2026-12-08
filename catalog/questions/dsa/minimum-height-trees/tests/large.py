"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def _relabel(rng, links):
    # Shuffle the node labels and the direction of each link, so no test looks like its own generator.
    labels = list(range(N))
    rng.shuffle(labels)
    out = []
    for a, b in links:
        pair = [labels[a], labels[b]]
        if rng.int(0, 1):
            pair.reverse()
        out.append(pair)
    rng.shuffle(out)
    return {"n": N, "edges": out}


def random_tree(rng):
    # Each new node attaches to a random earlier node, which gives short, bushy branches with some long ones.
    links = [(rng.int(0, i - 1), i) for i in range(1, N)]
    return _relabel(rng, links)


def long_path(rng):
    # One line of nodes, so the tallest tree is the deepest possible and the best roots sit in the middle.
    links = [(i, i + 1) for i in range(N - 1)]
    return _relabel(rng, links)


def broom(rng):
    # A long handle with a bundle of leaves at the far end.
    handle = 10_000
    links = [(i, i + 1) for i in range(handle - 1)]
    links += [(handle - 1, leaf) for leaf in range(handle, N)]
    return _relabel(rng, links)
