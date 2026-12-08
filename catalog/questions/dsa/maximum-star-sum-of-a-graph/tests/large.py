"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def big_random(rng):
    # Random edges with no pair joined twice, and random values in the full range.
    seen, edges = set(), []
    while len(edges) < 100_000:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a == b:
            continue
        key = (a, b) if a < b else (b, a)
        if key in seen:
            continue
        seen.add(key)
        edges.append([a, b])
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"vals": vals, "edges": edges, "k": 37}


def big_hub(rng):
    # Node 0 is joined to every other node, so one centre sorts almost the whole graph's edges.
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    edges = [[0, i] for i in range(1, N)]
    return {"vals": vals, "edges": edges, "k": N - 1}
