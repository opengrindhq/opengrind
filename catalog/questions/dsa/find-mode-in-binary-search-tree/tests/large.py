"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Trees are returned in level order, with null for a missing child of a node that is present."""

N = 10_000


def random_bst(rng):
    # Insert random values in order. A value equal to a node goes to its left, so the tree stays a valid
    # binary search tree.
    keys, lefts, rights = [], [], []
    for _ in range(N):
        v = rng.int(-1000, 1000)
        idx = len(keys)
        keys.append(v)
        lefts.append(-1)
        rights.append(-1)
        if idx == 0:
            continue
        cur = 0
        while True:
            if v <= keys[cur]:
                if lefts[cur] == -1:
                    lefts[cur] = idx
                    break
                cur = lefts[cur]
            else:
                if rights[cur] == -1:
                    rights[cur] = idx
                    break
                cur = rights[cur]
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node == -1:
            out.append(None)
            continue
        out.append(keys[node])
        queue.append(lefts[node])
        queue.append(rights[node])
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def equal_chain(rng):
    # Every node holds 3 and every node has only a left child: a chain of N nodes.
    out = [3]
    for _ in range(N - 1):
        out.append(3)
        out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def sorted_chain(rng):
    # Values 1 to N, each the right child of the one before: a chain that leans one way.
    out = []
    for k in range(1, N + 1):
        out.append(k)
        if k < N:
            out.append(None)
    return {"root": out}
