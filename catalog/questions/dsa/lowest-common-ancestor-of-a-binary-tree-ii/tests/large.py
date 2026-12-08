"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10000


def _level_order(vals, kids):
    # Tokens in level order: each present node lists its two children, with None for a missing side.
    out = [vals[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        slots = kids[node] + [None] * (2 - len(kids[node]))
        for c in slots:
            if c is None:
                out.append(None)
            else:
                out.append(vals[c])
                queue.append(c)
    while out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    vals = rng.sample(range(-1_000_000_000, 1_000_000_001), N)
    kids = [[] for _ in range(N)]
    for i in range(1, N):
        while True:
            parent = rng.int(0, i - 1)
            if len(kids[parent]) < 2:
                kids[parent].append(i)
                break
    i = rng.int(0, N - 1)
    j = rng.int(0, N - 1)
    while j == i:
        j = rng.int(0, N - 1)
    return {"root": _level_order(vals, kids), "p": vals[i], "q": vals[j]}


def chain(rng):
    # A line of N nodes going right, so p is always above q or the other way round.
    vals = rng.sample(range(-1_000_000_000, 1_000_000_001), N)
    out = [vals[0]]
    for v in vals[1:]:
        out += [None, v]
    i = rng.int(0, N - 2)
    j = rng.int(i + 1, N - 1)
    return {"root": out, "p": vals[i], "q": vals[j]}
