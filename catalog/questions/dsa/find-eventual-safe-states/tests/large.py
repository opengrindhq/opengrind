"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _random_graph(rng, n, arrows, forward_share):
    lists = [set() for _ in range(n)]
    for _ in range(arrows):
        u = rng.int(0, n - 1)
        if u < n - 1 and rng.int(1, 100) <= forward_share:
            v = rng.int(u + 1, n - 1)  # forward arrows cannot make a loop
        else:
            v = rng.int(0, n - 1)
        lists[u].add(v)
    return [sorted(s) for s in lists]


def random_small(rng):
    n = rng.int(3, 8)
    return {"graph": _random_graph(rng, n, rng.int(3, 12), 60)}


def random_medium(rng):
    return {"graph": _random_graph(rng, 200, 400, 70)}


def long_chain(rng):
    n = 10000
    return {"graph": [[i + 1] for i in range(n - 1)] + [[]]}


def long_ring(rng):
    n = 10000
    return {"graph": [[i + 1] for i in range(n - 1)] + [[0]]}


def random_large(rng):
    return {"graph": _random_graph(rng, 10000, 40000, 90)}
