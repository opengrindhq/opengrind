N = 10_000


# A random tree of up to N nodes, built level by level; each node gets 0, 1 or 2 children.
def random_tree(rng):
    out = [rng.int(-1000, 1000)]
    count = 1
    i = 0
    while i < len(out):
        if out[i] is not None:
            for _ in range(2):
                if count < N and rng.int(0, 2) > 0:
                    out.append(rng.int(-1000, 1000))
                    count += 1
                else:
                    out.append(None)
        i += 1
    while out[-1] is None:
        out.pop()
    return {"root": out}


# Every node has only a left child: the leftmost leaf is the last value.
def left_chain(rng):
    vals = [rng.int(-1000, 1000) for _ in range(N)]
    out = [vals[0]]
    for v in vals[1:]:
        out.append(v)
        out.append(None)
    out.pop()
    return {"root": out}


# Every node has only a right child: the leftmost leaf is the last value.
def right_chain(rng):
    vals = [rng.int(-1000, 1000) for _ in range(N)]
    out = [vals[0], None]
    for v in vals[1:]:
        out.append(v)
        out.append(None)
    out.pop()
    return {"root": out}
