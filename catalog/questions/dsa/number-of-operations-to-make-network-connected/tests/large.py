"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_cables(rng):
    seen = set()
    connections = []
    while len(connections) < N:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a == b:
            continue
        key = (min(a, b), max(a, b))
        if key in seen:
            continue
        seen.add(key)
        connections.append([a, b])
    return {"n": N, "connections": connections}


def two_halves(rng):
    half = N // 2
    connections = [[i, i + 1] for i in range(half - 1)]
    connections += [[i, i + 1] for i in range(half, N - 1)]
    connections.append([0, 2])
    rng.shuffle(connections)
    return {"n": N, "connections": connections}


def short_line(rng):
    # A single line through every computer except the last one: one cable short of a connected network.
    connections = [[i, i + 1] for i in range(N - 2)]
    rng.shuffle(connections)
    return {"n": N, "connections": connections}
