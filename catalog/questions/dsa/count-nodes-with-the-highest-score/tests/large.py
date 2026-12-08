"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def relabel(shape_parent, rng):
    # Keep the shape, shuffle the labels. Node 0 stays the root; every other label is used once.
    labels = list(range(1, N))
    rng.shuffle(labels)
    name = [0] + labels
    out = [-1] * N
    for k in range(1, N):
        out[name[k]] = name[shape_parent[k]]
    return out


def random_binary(rng):
    # Each new node hangs under a node that still has room for a child, so every node has at most two.
    shape_parent = [-1] * N
    kids = [0] * N
    room = [0]
    for k in range(1, N):
        j = rng.int(0, len(room) - 1)
        p = room[j]
        shape_parent[k] = p
        kids[p] += 1
        if kids[p] == 2:
            room[j] = room[-1]
            room.pop()
        room.append(k)
    return {"parents": relabel(shape_parent, rng)}


def chain(rng):
    # A single path from the root: the deepest possible tree, which breaks recursive walks.
    return {"parents": relabel([-1] + [k - 1 for k in range(1, N)], rng)}


def heap(rng):
    # A complete binary tree, the most balanced shape at this size.
    return {"parents": relabel([-1] + [(k - 1) // 2 for k in range(1, N)], rng)}
