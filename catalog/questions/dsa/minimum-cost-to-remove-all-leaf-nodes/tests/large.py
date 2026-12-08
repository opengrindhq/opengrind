N = 100_000


def chain_max(rng):
    # One long chain: every node has a single child, so the tree is as deep as it is wide.
    out = [0]
    for _ in range(N - 1):
        out.append(rng.int(0, 10_000))
        out.append(None)
    out.pop()
    return {"root": out}


def random_max(rng):
    # A random binary tree of 99,999 nodes, listed level by level with nulls for missing children.
    n = 99_999
    vals = [rng.int(0, 10_000) for _ in range(n)]
    left = [None] * n
    right = [None] * n
    made = 1
    head = 0
    while made < n:
        left[head] = made
        made += 1
        if made < n and rng.int(0, 1) == 1:
            right[head] = made
            made += 1
        head += 1
    out = [vals[0]]
    for i in range(n):
        out.append(None if left[i] is None else vals[left[i]])
        out.append(None if right[i] is None else vals[right[i]])
    while out[-1] is None:
        out.pop()
    return {"root": out}


def full_max(rng):
    # A perfect tree of 65,535 nodes (16 full levels), every value at the limit.
    return {"root": [10_000] * 65_535}
