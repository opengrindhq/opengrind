"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500
ROUTES = 60_000


def layered_routes(rng):
    # Every route goes from a lower city to a higher one, so there are no loops at all.
    edges = []
    for _ in range(ROUTES):
        a = rng.int(0, N - 2)
        edges.append([a, rng.int(a + 1, N - 1), rng.int(-1000, 1000)])
    return {"vertex_count": N, "edges": edges, "source": 0}


def extreme_routes(rng):
    # Costs are only ever -1000 or 1000, the limits, on routes that still go from lower to higher cities.
    edges = []
    for _ in range(ROUTES):
        a = rng.int(0, N - 2)
        edges.append([a, rng.int(a + 1, N - 1), -1000 if rng.int(0, 1) == 0 else 1000])
    return {"vertex_count": N, "edges": edges, "source": rng.int(0, N - 1)}


def loop_routes(rng):
    # Same kind of forward routes, plus a loop 0 to N-1 and back that totals -1000: a negative loop.
    edges = [[0, N - 1, 0], [N - 1, 0, -1000]]
    for _ in range(ROUTES):
        a = rng.int(0, N - 2)
        edges.append([a, rng.int(a + 1, N - 1), rng.int(0, 1000)])
    return {"vertex_count": N, "edges": edges, "source": 1}
