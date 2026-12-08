# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Trees are given in level order, with None for a missing child.

N = 100_000


def random_max(rng):
    # A random shape: each new node goes under a random parent that still has a free child slot.
    vals = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    kids = [[None, None] for _ in range(N)]
    open_slots = [0]
    for i in range(1, N):
        j = rng.int(0, len(open_slots) - 1)
        p = open_slots[j]
        if kids[p][0] is None:
            kids[p][0] = i
        else:
            kids[p][1] = i
        if kids[p][1] is not None:
            open_slots[j] = open_slots[-1]
            open_slots.pop()
        open_slots.append(i)
    out = [vals[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        x = queue[head]
        head += 1
        for c in kids[x]:
            if c is None:
                out.append(None)
            else:
                out.append(vals[c])
                queue.append(c)
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def chain_max(rng):
    # A single path where every node has a left child and no right child.
    vals = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    out = [vals[0]]
    for i in range(1, N):
        out.append(vals[i])
        out.append(None)
    out.pop()
    return {"root": out}


def full_max(rng):
    # A complete tree: every level is full except the last, which ends at a left child.
    return {"root": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}
