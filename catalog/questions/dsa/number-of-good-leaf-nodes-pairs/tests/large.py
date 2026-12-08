def balanced_tree(rng):
    # Full binary tree of depth 9 (1023 nodes: 2^10 - 1 = 1023)
    vals = [rng.int(1, 100) for _ in range(1023)]
    return {"root": vals, "distance": rng.int(2, 6)}


def random_tree(rng):
    # Tree of 800 elements with sporadic null branches
    nodes = [1]
    for _ in range(800):
        if rng.int(1, 10) == 1:
            nodes.append(None)
        else:
            nodes.append(rng.int(1, 100))
    return {"root": nodes, "distance": rng.int(3, 8)}
