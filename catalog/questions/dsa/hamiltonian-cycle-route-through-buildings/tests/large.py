# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 12


def _points(rng):
    # Head at (0,0); building x values are distinct and never zero, so all points differ.
    xs = [0] + [i * 90 - 500 for i in range(1, N)]
    ys = [0] + [rng.int(-1000, 1000) for _ in range(N - 1)]
    return xs, ys


def _matrix(rng, pct):
    adj = [[0] * N for _ in range(N)]
    for i in range(N):
        for j in range(i + 1, N):
            if rng.int(0, 99) < pct:
                adj[i][j] = 1
                adj[j][i] = 1
    return adj


def dense_random(rng):
    xs, ys = _points(rng)
    return {"xs": xs, "ys": ys, "adjacent": _matrix(rng, 60)}


def ring_chords(rng):
    # A loop through every point is planted, so a route always exists.
    xs, ys = _points(rng)
    order = list(range(1, N))
    rng.shuffle(order)
    cycle = [0] + order
    adj = _matrix(rng, 15)
    for k in range(N):
        a = cycle[k]
        b = cycle[(k + 1) % N]
        adj[a][b] = 1
        adj[b][a] = 1
    return {"xs": xs, "ys": ys, "adjacent": adj}


def one_door(rng):
    # The head has exactly one road, so no route can leave and return by two roads.
    xs, ys = _points(rng)
    adj = _matrix(rng, 70)
    for j in range(N):
        adj[0][j] = 0
        adj[j][0] = 0
    adj[0][1] = 1
    adj[1][0] = 1
    return {"xs": xs, "ys": ys, "adjacent": adj}
