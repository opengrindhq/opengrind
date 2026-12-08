"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Trees are written in level order, with null for each missing child and trailing nulls dropped.
Expected outputs are computed by the build, never written here."""

N = 1000


def left_chain(rng):
    # A tree that only goes left, 1000 nodes deep. The bottom node is the only left leaf.
    values = [rng.int(-1000, 1000) for _ in range(N)]
    out = [values[0]]
    for v in values[1:]:
        out.append(v)
        out.append(None)
    out.pop()
    return {"root": out}


def random_tree(rng):
    # Fill the tree breadth first. Each node gets two child slots, and about a third of them stay empty,
    # until the tree reaches 1000 nodes.
    out = [rng.int(-1000, 1000)]
    waiting = [0]
    count = 1
    head = 0
    while head < len(waiting):
        for _ in range(2):
            if count < N and rng.int(0, 2) > 0:
                out.append(rng.int(-1000, 1000))
                waiting.append(len(out) - 1)
                count += 1
            else:
                out.append(None)
        head += 1
    while out and out[-1] is None:
        out.pop()
    return {"root": out}
