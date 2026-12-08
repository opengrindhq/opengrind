"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def small_dag(rng):
    n = 8
    edges = []
    for a in range(n):
        for b in range(a + 1, n):
            if rng.int(0, 2) == 0:
                edges.append([a, b])
    colors = "".join(chr(97 + rng.int(0, 25)) for _ in range(n))
    return {"colors": colors, "edges": edges}


def long_chain(rng):
    colors = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    edges = [[i, i + 1] for i in range(N - 1)]
    return {"colors": colors, "edges": edges}


def large_dag(rng):
    # Arrows only point forward, so there is no loop; the colors are random.
    colors = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    seen = set()
    edges = []
    while len(edges) < N:
        a = rng.int(0, N - 2)
        b = rng.int(a + 1, N - 1)
        if (a, b) not in seen:
            seen.add((a, b))
            edges.append([a, b])
    return {"colors": colors, "edges": edges}


def large_ring(rng):
    # The chain from long_chain, closed back on its first node.
    colors = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    edges = [[i, i + 1] for i in range(N - 1)] + [[N - 1, 0]]
    return {"colors": colors, "edges": edges}
