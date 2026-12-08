"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_NODES = 2000


def deep_chain(rng):
    # A right-leaning chain of 2000 nodes: each node has only a right child, one level deeper than the last.
    values = [rng.int(-100, 100) for _ in range(MAX_NODES)]
    out = []
    for v in values:
        out.append(v)
        out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def random_small(rng):
    return {"root": _random_tree(rng, rng.int(5, 30))}


def random_large(rng):
    return {"root": _random_tree(rng, MAX_NODES)}


def _random_tree(rng, n):
    values = [rng.int(-100, 100) for _ in range(n)]
    out = [values[0]]
    placed = 1
    idx = 0
    while idx < len(out):
        if out[idx] is None:
            idx += 1
            continue
        for _ in range(2):
            if placed < n and rng.int(0, 2) > 0:
                out.append(values[placed])
                placed += 1
            else:
                out.append(None)
        idx += 1
    while out and out[-1] is None:
        out.pop()
    return out
