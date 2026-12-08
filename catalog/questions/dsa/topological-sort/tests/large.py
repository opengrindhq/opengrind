"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000


def long_chain(rng):
    return {"adj": [[i + 1] for i in range(N - 1)] + [[]]}


def reverse_chain(rng):
    adj = [[] for _ in range(N)]
    for i in range(1, N):
        adj[i].append(i - 1)
    return {"adj": adj}


def random_dag(rng):
    adj = [[] for _ in range(N)]
    for _ in range(N):
        a = rng.int(0, N - 2)
        b = rng.int(a + 1, N - 1)
        adj[a].append(b)
    return {"adj": adj}


def big_star(rng):
    adj = [[] for _ in range(N)]
    adj[0] = list(range(1, N))
    return {"adj": adj}
