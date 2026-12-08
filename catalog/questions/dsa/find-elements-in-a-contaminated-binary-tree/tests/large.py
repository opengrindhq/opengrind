"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _serialize(present):
    # Level order with null gaps, as the tree is given: a present node lists both of its children,
    # with null for a missing one, and trailing nulls are dropped.
    out = [-1]
    queue = [1]
    head = 0
    while head < len(queue):
        index = queue[head]
        head += 1
        for child in (2 * index, 2 * index + 1):
            if child in present:
                out.append(-1)
                queue.append(child)
            else:
                out.append(None)
    while out and out[-1] is None:
        out.pop()
    return out


def _calls(tree, targets):
    return {"calls": ["FindElements"] + ["find"] * len(targets), "inputs": [[tree]] + [[t] for t in targets]}


def _targets(rng, values, count):
    # Half the targets are values that are really in the tree, half are random numbers up to a million.
    out = []
    for _ in range(count):
        if rng.int(0, 1) == 0:
            out.append(values[rng.int(0, len(values) - 1)])
        else:
            out.append(rng.int(0, 1_000_000))
    return out


def random_tree(rng):
    # Level by level, each child of a present node is present about nine times in ten.
    present = {1}
    for index in range(2, 2 ** 13):
        if index // 2 in present and rng.int(0, 9) < 9:
            present.add(index)
    values = [index - 1 for index in sorted(present)]
    return _calls(_serialize(present), _targets(rng, values, 10_000))


def full_tree(rng):
    # A complete tree with 13 levels, so 8,191 nodes.
    present = set(range(1, 2 ** 13))
    values = [index - 1 for index in sorted(present)]
    return _calls(_serialize(present), _targets(rng, values, 10_000))


def tall_chain(rng):
    # A left chain 20 levels tall, with a right child added at some levels.
    present = {1}
    for k in range(1, 20):
        present.add(2 ** k)
        if k < 19 and rng.int(0, 1) == 0:
            present.add(2 ** k + 1)
    values = [index - 1 for index in sorted(present)]
    return _calls(_serialize(present), _targets(rng, values, 4_000))
