"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_same(rng):
    # A complete tree of 100 nodes, all holding one value. The array has no gaps.
    v = rng.int(0, 99)
    return {"root": [v] * 100}


def chain_one_off(rng):
    # 100 nodes in a left-leaning chain, all the same except the deepest one.
    v = rng.int(0, 98)
    vals = [v] * 100
    vals[99] = v + 1
    # Level order: the root, its left child, then a gap for the missing right child before each next node.
    out = [vals[0], vals[1]]
    for k in range(2, 100):
        out.append(None)
        out.append(vals[k])
    return {"root": out}


def wide_one_off(rng):
    # A complete tree of 100 nodes with one leaf holding a different value.
    v = rng.int(0, 98)
    vals = [v] * 100
    vals[rng.int(50, 99)] = v + 1
    return {"root": vals}
