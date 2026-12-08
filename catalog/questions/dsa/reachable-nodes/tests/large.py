"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 1000


def chain_path(rng):
    # Node i points to node i + 1, so the start at 0 reaches every node.
    return {"n": N, "sources": list(range(N - 1)), "targets": list(range(1, N))}


def random_graph(rng):
    return {
        "n": N,
        "sources": [rng.int(0, N - 1) for _ in range(N)],
        "targets": [rng.int(0, N - 1) for _ in range(N)],
    }


def self_loops(rng):
    # Every edge goes from a node back to itself, in a shuffled order.
    nodes = list(range(N))
    rng.shuffle(nodes)
    return {"n": N, "sources": nodes, "targets": list(nodes)}


def big_cycle(rng):
    order = list(range(N))
    rng.shuffle(order)
    return {"n": N, "sources": order, "targets": order[1:] + order[:1]}


def random_mid(rng):
    return {
        "n": 30,
        "sources": [rng.int(0, 29) for _ in range(40)],
        "targets": [rng.int(0, 29) for _ in range(40)],
    }


def random_tiny(rng):
    return {
        "n": 6,
        "sources": [rng.int(0, 5) for _ in range(5)],
        "targets": [rng.int(0, 5) for _ in range(5)],
    }
