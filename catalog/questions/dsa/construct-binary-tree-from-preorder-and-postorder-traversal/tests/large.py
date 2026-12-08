"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30


def _random_tree(rng, n):
    # Preorder and postorder lists of a random binary tree with n nodes. Nodes are first numbered in
    # preorder, then renamed by a random permutation so the values are not in order.
    pre, post = [], []

    def grow(size):
        if size == 0:
            return
        label = len(pre) + 1
        pre.append(label)
        left = rng.int(0, size - 1)
        grow(left)
        grow(size - 1 - left)
        post.append(label)

    grow(n)
    names = list(range(1, n + 1))
    rng.shuffle(names)
    return [names[v - 1] for v in pre], [names[v - 1] for v in post]


def random_thirty(rng):
    pre, post = _random_tree(rng, N)
    return {"preorder": pre, "postorder": post}


def left_chain_thirty(rng):
    return {"preorder": list(range(N, 0, -1)), "postorder": list(range(1, N + 1))}


def right_chain_thirty(rng):
    return {"preorder": list(range(1, N + 1)), "postorder": list(range(N, 0, -1))}
