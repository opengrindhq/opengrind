"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. A list is written as [value, next position, child position] per node, position 0 is the head,
and null means none."""


def _records(level):
    # level = [[value, child level or None], ...]. Each level's nodes sit next to each other in the records.
    if not level:
        return []
    out = []

    def add(lvl):
        start = len(out)
        for i, (val, child) in enumerate(lvl):
            out.append([val, start + i + 1 if i + 1 < len(lvl) else None, None])
        for i, (val, child) in enumerate(lvl):
            if child:
                out[start + i][2] = len(out)
                add(child)

    add(level)
    return out


def random_levels(rng):
    # Exactly 1,000 nodes: each level takes some of the nodes, the rest go into children of its nodes.
    def build(count, depth):
        k = count if depth == 8 else rng.int(1, min(count, 30))
        nodes = [[rng.int(1, 100000), None] for _ in range(k)]
        rest = count - k
        order = list(range(k))
        rng.shuffle(order)
        for pos, i in enumerate(order):
            if rest == 0:
                break
            chunk = rest if pos == k - 1 else rng.int(1, rest)
            nodes[i][1] = build(chunk, depth + 1)
            rest -= chunk
        return nodes

    return {"head": _records(build(1000, 0))}


def deep_chain(rng):
    # 500 nodes, each with a child list holding the next node: the nesting is 500 levels deep.
    inner = None
    for _ in range(499):
        inner = [[rng.int(1, 100000), inner]]
    return {"head": _records([[rng.int(1, 100000), inner]])}


def wide_children(rng):
    # 500 top-level nodes, each with one child: 1,000 nodes in all.
    top = [[rng.int(1, 100000), [[rng.int(1, 100000), None]]] for _ in range(500)]
    return {"head": _records(top)}
