"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50_000
M = 100_000


def random_web(rng):
    edges = []
    for _ in range(M):
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if v == u:
            v = (u + 1) % N
        edges.append([u, v, rng.int(1, 100_000)])
    return {"n": N, "edges": edges, "disappear": [rng.int(1, 100_000) for _ in range(N)]}


def long_chain(rng):
    # A single path from junction 0 to the far end: every junction is reached, one step after another.
    return {"n": N, "edges": [[i, i + 1, 1] for i in range(N - 1)], "disappear": [100_000] * N}


def all_vanish_at_once(rng):
    # Every junction except the start vanishes at time 1, so nothing else can be reached.
    edges = []
    for _ in range(M):
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if v == u:
            v = (u + 1) % N
        edges.append([u, v, rng.int(1, 100_000)])
    return {"n": N, "edges": edges, "disappear": [1] * N}
