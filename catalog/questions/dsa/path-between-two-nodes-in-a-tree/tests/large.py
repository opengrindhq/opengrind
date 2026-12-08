"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def two_chains(rng):
    # A long spine, then two branches hanging off its end. The two far ends are deep and share only the spine,
    # so checking every ancestor of one end against the other is slow.
    labels = list(range(N))
    rng.shuffle(labels)
    spine = labels[:50_000]
    branch_a = labels[50_000:75_000]
    branch_b = labels[75_000:]
    parent = [-1] * N
    for i in range(1, len(spine)):
        parent[spine[i]] = spine[i - 1]
    hub = spine[-1]
    for branch in (branch_a, branch_b):
        parent[branch[0]] = hub
        for i in range(1, len(branch)):
            parent[branch[i]] = branch[i - 1]
    return {"parent": parent, "n1": branch_a[-1], "n2": branch_b[-1]}


def random_tree(rng):
    labels = list(range(N))
    rng.shuffle(labels)
    parent = [-1] * N
    for i in range(1, N):
        parent[labels[i]] = labels[rng.int(0, i - 1)]
    return {"parent": parent, "n1": rng.int(0, N - 1), "n2": rng.int(0, N - 1)}


def balanced_tree(rng):
    # Heap-shaped: node i hangs under (i - 1) // 2, so the depth stays near log2(n).
    parent = [-1] + [(i - 1) // 2 for i in range(1, N)]
    return {"parent": parent, "n1": rng.int(0, N - 1), "n2": rng.int(0, N - 1)}
