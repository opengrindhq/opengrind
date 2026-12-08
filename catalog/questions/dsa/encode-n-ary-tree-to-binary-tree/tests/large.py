# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def _serialize(children, root):
    # Level order: the root, then each node's children followed by -1.
    tokens = [root]
    queue = [root]
    for v in queue:
        for c in children[v]:
            tokens.append(c)
            queue.append(c)
        tokens.append(-1)
    return tokens


def random_tree(rng):
    # Each node after the first picks an earlier node as its parent, so the shape is random.
    labels = list(range(1, N + 1))
    rng.shuffle(labels)
    children = {lab: [] for lab in labels}
    for i in range(1, N):
        children[labels[rng.int(0, i - 1)]].append(labels[i])
    return {"tokens": _serialize(children, labels[0])}


def chain_tree(rng):
    # One path 1 -> 2 -> ... -> N, so the depth is N and no recursion can go that deep.
    tokens = [1]
    for v in range(1, N):
        tokens += [v + 1, -1]
    tokens.append(-1)
    return {"tokens": tokens}


def star_tree(rng):
    # One root with every other node as a child. Labels are shuffled so the root is not always 1.
    labels = list(range(1, N + 1))
    rng.shuffle(labels)
    tokens = [labels[0]] + labels[1:] + [-1]
    tokens += [-1] * (N - 1)
    return {"tokens": tokens}
