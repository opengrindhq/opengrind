# Generators for the large tests. Each takes the harness rng and returns the arguments by name.

N = 100_000


def long_path(rng):
    # A triangle at one end of a single chain of nodes: the deepest answers.
    edges = [[0, 1], [1, 2], [2, 0]]
    for i in range(3, N):
        edges.append([i - 1, i])
    return {"n": N, "edges": edges}


def random_tree(rng):
    # Each new node attaches to a random earlier node, so the shape is irregular.
    edges = [[0, 1], [1, 2], [2, 0]]
    for v in range(3, N):
        edges.append([rng.int(0, v - 1), v])
    return {"n": N, "edges": edges}


def unreachable_half(rng):
    # A star around the triangle, and a separate chain that never reaches it.
    edges = [[0, 1], [1, 2], [2, 0]]
    for v in range(3, 50_000):
        edges.append([0, v])
    for v in range(50_001, N):
        edges.append([v - 1, v])
    return {"n": N, "edges": edges}
