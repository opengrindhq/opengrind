N = 100_000


def full_land(rng):
    return {"tree": [1] * N}


def random_tree(rng):
    return {"tree": [rng.int(0, 1) for _ in range(N)]}


def deep_chain(rng):
    tree = []
    for i in range(N - 1):
        tree.append(1 if i % 2 == 0 else None)
    return {"tree": tree}


def sparse_water(rng):
    tree = [1] * N
    for i in rng.sample(list(range(N)), 300):
        tree[i] = 0
    return {"tree": tree}


def deep_water_bottom(rng):
    # A right-leaning chain of 50,000 nodes whose lowest node is water. Every node has that water block in its subtree, so no island exists and the answer is 0.
    tree = [1 if i % 2 == 0 else None for i in range(N)]
    tree[N - 2] = 0
    return {"tree": tree}
