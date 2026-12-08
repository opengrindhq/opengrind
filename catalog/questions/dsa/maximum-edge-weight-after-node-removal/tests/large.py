"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_graph(rng):
    frm, to, wts = [], [], []
    for _ in range(N):
        u = rng.int(0, N - 1)
        v = (u + rng.int(1, N - 1)) % N
        frm.append(u)
        to.append(v)
        wts.append(rng.int(0, 10_000))
    return {"node_count": N, "from_nodes": frm, "to_nodes": to, "weights": wts, "removed": rng.int(0, N - 1)}


def full_chain(rng):
    # A path where every edge has the largest weight; removing a middle node keeps most of it.
    return {"node_count": N, "from_nodes": list(range(N - 1)), "to_nodes": list(range(1, N)), "weights": [10_000] * (N - 1), "removed": N // 2}


def star_weights(rng):
    # A hub joined to every other node; the leaf removed is the last one.
    return {"node_count": N, "from_nodes": [0] * (N - 1), "to_nodes": list(range(1, N)), "weights": [(i * 7919) % 10_000 for i in range(1, N)], "removed": N - 1}
