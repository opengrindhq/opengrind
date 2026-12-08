"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def long_path(rng):
    # One chain of nodes in a random order: the deepest possible tree.
    perm = list(range(N))
    rng.shuffle(perm)
    adj = [[] for _ in range(N)]
    for i in range(N - 1):
        a = perm[i]
        b = perm[i + 1]
        adj[a].append(b)
        adj[b].append(a)
    return {"adj": adj, "k": 2}


def random_tree(rng):
    # Each new node hangs off a random earlier node, then labels are shuffled.
    perm = list(range(N))
    rng.shuffle(perm)
    adj = [[] for _ in range(N)]
    for i in range(1, N):
        p = rng.int(0, i - 1)
        a = perm[i]
        b = perm[p]
        adj[a].append(b)
        adj[b].append(a)
    return {"adj": adj, "k": 5}


def star(rng):
    # Node 0 joined to every other node.
    adj = [[] for _ in range(N)]
    for i in range(1, N):
        adj[0].append(i)
        adj[i].append(0)
    return {"adj": adj, "k": N}
