"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def long_line(rng):
    # Every city has one road to the next, and the last city has none.
    edges = [i + 1 for i in range(N - 1)] + [-1]
    return {"edges": edges, "node1": 0, "node2": rng.int(1, N - 1)}


def big_ring(rng):
    # Every city is on one loop, so both walks go all the way round.
    edges = [(i + 1) % N for i in range(N)]
    return {"edges": edges, "node1": rng.int(0, N - 1), "node2": rng.int(0, N - 1)}


def random_web(rng):
    # About one city in ten has no road out; the others point at a random city, never at themselves.
    edges = []
    for i in range(N):
        if rng.int(0, 9) == 0:
            edges.append(-1)
            continue
        j = rng.int(0, N - 1)
        if j == i:
            j = (j + 1) % N
        edges.append(j)
    return {"edges": edges, "node1": rng.int(0, N - 1), "node2": rng.int(0, N - 1)}
