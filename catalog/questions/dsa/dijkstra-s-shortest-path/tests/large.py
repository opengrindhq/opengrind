"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def long_chain(rng):
    # Towns in a line, each road slow: the farthest town is about 10^8 minutes away.
    edges = [[i, i + 1, rng.int(9_000, 10_000)] for i in range(N - 1)]
    return {"vertex_count": N, "edges": edges, "source": 0}


def random_roads(rng):
    edges = [[rng.int(0, N - 1), rng.int(0, N - 1), rng.int(0, 10_000)] for _ in range(50_000)]
    return {"vertex_count": N, "edges": edges, "source": rng.int(0, N - 1)}


def star_roads(rng):
    # Town 0 is a hub that every other town is joined to, plus some extra roads between the rest.
    edges = [[0, i, rng.int(0, 10_000)] for i in range(1, N)]
    edges += [[rng.int(1, N - 1), rng.int(1, N - 1), rng.int(0, 10_000)] for _ in range(5_000)]
    return {"vertex_count": N, "edges": edges, "source": 5_000}
