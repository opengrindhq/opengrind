# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000
N_SMALL = 15


def random_tree_small(rng):
    ids = []
    seen = set()
    while len(ids) < N_SMALL:
        v = rng.int(1, 1_000_000_000)
        if v not in seen:
            seen.add(v)
            ids.append(v)
    parents = [0] * N_SMALL
    for i in range(1, N_SMALL):
        parents[i] = ids[rng.int(0, i - 1)]
    order = list(range(N_SMALL))
    rng.shuffle(order)
    return {'ids': [ids[k] for k in order], 'parent_ids': [parents[k] for k in order]}


def random_tree_big(rng):
    # Each object's parent is a random earlier object, so the tree is bushy and about log n deep.
    ids = []
    seen = set()
    while len(ids) < N:
        v = rng.int(1, 1_000_000_000)
        if v not in seen:
            seen.add(v)
            ids.append(v)
    parents = [0] * N
    for i in range(1, N):
        parents[i] = ids[rng.int(0, i - 1)]
    order = list(range(N))
    rng.shuffle(order)
    return {'ids': [ids[k] for k in order], 'parent_ids': [parents[k] for k in order]}


def chain_big(rng):
    # One object under the next: a single path 100,000 objects long, in shuffled order.
    ids = []
    seen = set()
    while len(ids) < N:
        v = rng.int(1, 1_000_000_000)
        if v not in seen:
            seen.add(v)
            ids.append(v)
    parents = [0] + ids[:-1]
    order = list(range(N))
    rng.shuffle(order)
    return {'ids': [ids[k] for k in order], 'parent_ids': [parents[k] for k in order]}


def star_big(rng):
    # One root with every other object as its child.
    ids = []
    seen = set()
    while len(ids) < N:
        v = rng.int(1, 1_000_000_000)
        if v not in seen:
            seen.add(v)
            ids.append(v)
    parents = [0] + [ids[0]] * (N - 1)
    order = list(range(N))
    rng.shuffle(order)
    return {'ids': [ids[k] for k in order], 'parent_ids': [parents[k] for k in order]}
