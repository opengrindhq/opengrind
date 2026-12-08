"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _values(rng):
    values = list(range(1, N + 1))
    rng.shuffle(values)
    return values


def big_cycle(rng):
    v = _values(rng)
    return {"node": [[v[i], [(i - 1) % N, (i + 1) % N]] for i in range(N)]}


def big_dense(rng):
    v = _values(rng)
    adj = [[] for _ in range(N)]

    def link(a, b):
        adj[a].append(b)
        adj[b].append(a)

    for i in range(1, N):
        link(i, rng.int(0, i - 1))
    extra = 0
    while extra < 150:
        a, b = rng.int(0, N - 1), rng.int(0, N - 1)
        if a != b and b not in adj[a]:
            link(a, b)
            extra += 1
    return {"node": [[v[i], adj[i]] for i in range(N)]}


def big_star(rng):
    v = _values(rng)
    centre = 1
    return {"node": [[v[i], [j for j in range(N) if j != centre]] if i == centre else [v[i], [centre]] for i in range(N)]}
