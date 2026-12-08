"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here.

A tree is written in level order with null gaps: each present node owns two slots, its left and right child,
and a null slot has no children of its own."""

NODES = 10000
LOW = -2147483648
HIGH = 2147483647


def random_tree(rng):
    out = [rng.int(LOW, HIGH)]
    present = [0]  # positions in out of the nodes whose two child slots are still to be written
    i = 0
    while i < len(present):
        i += 1
        for _ in range(2):
            if len(out) < NODES and rng.int(1, 100) <= 75:
                out.append(rng.int(LOW, HIGH))
                present.append(len(out) - 1)
            else:
                out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def deep_chain(rng):
    # Every node has only a right child, so there is one node in each row.
    values = [rng.int(LOW, HIGH) for _ in range(NODES)]
    out = []
    for v in values[:-1]:
        out.extend([v, None])
    out.append(values[-1])
    return {"root": out}
