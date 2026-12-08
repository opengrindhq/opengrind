"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
M = 20_000


def random_graph(rng):
    # A random tree first, so every intersection is reachable, then extra roads chosen at random.
    edges = []
    seen = set()
    for i in range(2, N + 1):
        p = rng.int(1, i - 1)
        edges.append([p, i])
        seen.add((p, i))
    while len(edges) < M:
        a = rng.int(1, N)
        b = rng.int(1, N)
        key = (min(a, b), max(a, b))
        if a == b or key in seen:
            continue
        seen.add(key)
        edges.append([a, b])
    return {"n": N, "edges": edges, "time": rng.int(1, 1000), "change": rng.int(1, 1000)}


def random_graph_limits(rng):
    # The same kind of graph, with the largest road time and light period.
    graph = random_graph(rng)
    graph["time"] = 1000
    graph["change"] = 1000
    return graph


def long_chain(rng):
    # Every intersection on one long road, from 1 at one end to n at the other; the middle is shuffled.
    middle = list(range(2, N))
    rng.shuffle(middle)
    order = [1] + middle + [N]
    edges = [[order[i], order[i + 1]] for i in range(N - 1)]
    return {"n": N, "edges": edges, "time": rng.int(1, 1000), "change": rng.int(1, 1000)}


def chain_with_triangle(rng):
    # A row of intersections with one shortcut from 1 to 3, so the two shortest routes differ by one road.
    edges = [[i, i + 1] for i in range(1, N)]
    edges.append([1, 3])
    return {"n": N, "edges": edges, "time": rng.int(1, 1000), "change": rng.int(1, 1000)}
