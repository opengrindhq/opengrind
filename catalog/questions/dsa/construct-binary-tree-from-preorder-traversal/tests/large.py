"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
A full tree with k internal nodes has 2k + 1 nodes; the loops below build the preorder and leaf flags."""


def random_tree(rng):
    # A random full binary tree with 2 to 150 internal nodes.
    k = rng.int(2, 150)
    pre = []
    leaf = []
    budget = k
    pending = 1
    while pending > 0:
        value = rng.int(-10**9, 10**9)
        if budget > 0 and (pending == 1 or rng.int(0, 1) == 1):
            pre.append(value)
            leaf.append(False)
            budget -= 1
            pending += 1
        else:
            pre.append(value)
            leaf.append(True)
            pending -= 1
    return {"pre": pre, "leaf": leaf}


def deep_comb(rng):
    # A chain of 499 internal nodes down the left, each with a leaf on its right, 999 nodes in all.
    k = 499
    pre = [rng.int(-10**9, 10**9) for _ in range(2 * k + 1)]
    leaf = [False] * k + [True] * (k + 1)
    return {"pre": pre, "leaf": leaf}


def max_random(rng):
    # A random full binary tree with the most internal nodes allowed: 499, so 999 nodes.
    k = 499
    pre = []
    leaf = []
    budget = k
    pending = 1
    while pending > 0:
        value = rng.int(-10**9, 10**9)
        if budget > 0 and (pending == 1 or rng.int(0, 1) == 1):
            pre.append(value)
            leaf.append(False)
            budget -= 1
            pending += 1
        else:
            pre.append(value)
            leaf.append(True)
            pending -= 1
    return {"pre": pre, "leaf": leaf}
