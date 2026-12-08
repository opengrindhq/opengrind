"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def small_graph(rng):
    n = rng.int(3, 12)
    pairs = [(u, v) for u in range(1, n + 1) for v in range(1, n + 1) if u != v]
    rng.shuffle(pairs)
    count = rng.int(2, min(len(pairs), 20))
    times = [[u, v, rng.int(0, 100)] for u, v in pairs[:count]]
    return {"times": times, "n": n, "k": rng.int(1, n)}


def dense_max(rng):
    # 100 nodes and 6,000 of the 9,900 possible one-way links, each with a random time up to 100.
    n = 100
    picks = rng.sample(range(n * (n - 1)), 6000)
    times = []
    for p in picks:
        u = p // (n - 1) + 1
        v = p % (n - 1) + 1
        if v >= u:
            v += 1
        times.append([u, v, rng.int(0, 100)])
    return {"times": times, "n": n, "k": rng.int(1, n)}


def chain_max(rng):
    # A long chain from node 1 to node 100, with some links back: the signal has to pass every node.
    n = 100
    times = [[i, i + 1, rng.int(50, 100)] for i in range(1, n)]
    times += [[i + 1, i, rng.int(0, 100)] for i in range(1, n, 2)]
    return {"times": times, "n": n, "k": 1}
