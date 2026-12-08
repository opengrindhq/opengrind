"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_tree(rng):
    # Each existing node writes two entries for its children; most children exist.
    tree = [rng.int(0, 10_000)]
    total = 1
    pending = 1
    while total < N and pending > 0:
        nxt = 0
        for _ in range(pending * 2):
            if total < N and rng.int(0, 99) < 90:
                tree.append(rng.int(0, 10_000))
                nxt += 1
                total += 1
            else:
                tree.append(None)
        pending = nxt
    while tree[-1] is None:
        tree.pop()
    return {"tree": tree}


def full_tree(rng):
    # Every slot filled at the value limit: the largest possible answer if it is a right leaf.
    return {"tree": [10_000] * N}


def spine_path(rng):
    # A single path from the root, each step going left or right at random.
    tree = [rng.int(0, 10_000)]
    for _ in range(N - 1):
        v = rng.int(0, 10_000)
        if rng.int(1, 2) == 1:
            tree += [v, None]
        else:
            tree += [None, v]
    while tree[-1] is None:
        tree.pop()
    return {"tree": tree}
