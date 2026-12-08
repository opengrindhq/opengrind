"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_dag(rng):
    # Shuffle the node labels, then only add edges from an earlier position to a later one: always acyclic.
    perm = list(range(1, N + 1))
    rng.shuffle(perm)
    seen = set()
    edges = []
    while len(edges) < 200_000:
        i = rng.int(0, N - 2)
        j = rng.int(i + 1, N - 1)
        if (i, j) in seen:
            continue
        seen.add((i, j))
        edges.append([perm[i], perm[j]])
    return {"n": N, "edges": edges, "source": perm[N // 2]}


def chain_long(rng):
    # One path through every node: each node has exactly one way.
    return {"n": N, "edges": [[i, i + 1] for i in range(1, N)], "source": 1}


def diamond_chain(rng):
    # Blocks of one node, two side nodes, then the next block's first node. Each block doubles the ways.
    blocks = 33_000
    edges = []
    for k in range(blocks):
        s = 3 * k + 1
        a, b, nxt = s + 1, s + 2, s + 3
        edges.append([s, a])
        edges.append([s, b])
        edges.append([a, nxt])
        edges.append([b, nxt])
    return {"n": 3 * blocks + 1, "edges": edges, "source": 1}
