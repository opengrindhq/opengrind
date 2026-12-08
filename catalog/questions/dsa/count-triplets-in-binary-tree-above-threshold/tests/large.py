# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def deep_chain(rng):
    # Every node has only a left child, so the tree is one long chain.
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    out = [vals[0]]
    for i in range(1, N):
        out.append(vals[i])
        out.append(None)
    out.pop()
    return {'root': out, 'x': rng.int(-20_000, 20_000)}


def random_tree(rng):
    # Each new node hangs under a random node that still has a free child slot.
    n = 100_000
    vals = [rng.int(-10_000, 10_000) for _ in range(n)]
    kids = [[] for _ in range(n)]
    slots = [0]
    for i in range(1, n):
        k = rng.int(0, len(slots) - 1)
        p = slots[k]
        kids[p].append(i)
        if len(kids[p]) == 2:
            slots[k] = slots[-1]
            slots.pop()
        slots.append(i)
    out = [vals[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for j in range(2):
            if j < len(kids[node]):
                child = kids[node][j]
                out.append(vals[child])
                queue.append(child)
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return {'root': out, 'x': rng.int(-5_000, 5_000)}


def full_tree(rng):
    # Every slot holds the largest value, so every triplet sums to 30,000.
    return {'root': [10_000] * N, 'x': 29_999}
