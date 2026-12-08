"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def complete_chain(rng):
    # 447 nodes where every two are paired: 99,681 pairs, close to the limit of 100,000.
    labels = sorted(rng.sample(range(1, 501), 447))
    pairs = [[labels[i], labels[j]] for i in range(447) for j in range(i + 1, 447)]
    return {"pairs": pairs}


def random_tree(rng):
    # A random tree on 300 labels; the pairs are every (ancestor, descendant) link of that tree.
    labels = rng.sample(range(1, 501), 300)
    ancestors = [[] for _ in range(300)]
    pairs = []
    for i in range(1, 300):
        p = rng.int(0, i - 1)
        ancestors[i] = ancestors[p] + [p]
        for a in ancestors[i]:
            x, y = labels[a], labels[i]
            pairs.append([min(x, y), max(x, y)])
    return {"pairs": pairs}
