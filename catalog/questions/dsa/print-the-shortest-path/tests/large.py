"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
M = 20_000


def random_roads(rng):
    # A tree first, so every town is reachable; then extra roads at random.
    roads = [[rng.int(1, i - 1), i, rng.int(1, 100_000)] for i in range(2, N + 1)]
    while len(roads) < M:
        a, b = rng.int(1, N), rng.int(1, N)
        if a != b:
            roads.append([a, b, rng.int(1, 100_000)])
    return {"n": N, "edges": roads}


def long_chain(rng):
    # Every road is nearly the largest weight, so the total is near the value limit.
    roads = [[i, i + 1, rng.int(99_000, 100_000)] for i in range(1, N)]
    return {"n": N, "edges": roads}


def cut_off_towns(rng):
    # Towns 1 to n - 1 are connected; the last town has no road at all.
    roads = [[rng.int(1, i - 1), i, rng.int(1, 100_000)] for i in range(2, N)]
    while len(roads) < M:
        a, b = rng.int(1, N - 1), rng.int(1, N - 1)
        if a != b:
            roads.append([a, b, rng.int(1, 100_000)])
    return {"n": N, "edges": roads}
