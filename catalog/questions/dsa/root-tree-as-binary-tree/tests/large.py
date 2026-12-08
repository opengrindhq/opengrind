N = 100_000


def path_row(rng):
    # One long path with shuffled labels: only the two ends have a single neighbour.
    labels = list(range(N))
    rng.shuffle(labels)
    return {"n": N, "edges": [[labels[i], labels[i + 1]] for i in range(N - 1)]}


def random_row(rng):
    # A random tree where no node ever gets more than three neighbours.
    degree = [0] * N
    edges = []
    for i in range(1, N):
        parent = rng.int(0, i - 1)
        while degree[parent] >= 3:
            parent = rng.int(0, i - 1)
        degree[parent] += 1
        degree[i] += 1
        edges.append([parent, i])
    labels = list(range(N))
    rng.shuffle(labels)
    return {"n": N, "edges": [[labels[a], labels[b]] for a, b in edges]}


def bushy_row(rng):
    # A complete binary tree: every inner node has exactly three neighbours.
    labels = list(range(N))
    rng.shuffle(labels)
    return {"n": N, "edges": [[labels[(i - 1) // 2], labels[i]] for i in range(1, N)]}
