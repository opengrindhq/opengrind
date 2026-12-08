"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are written in level order, with null for a missing child.
Expected outputs are computed by the build, never written here."""


def _random_tree(rng, count):
    # A random shape with `count` nodes at most, written level by level. Each node that exists writes its two
    # child slots: a value, or null.
    out = [rng.int(-100, 100)]
    queue, head, made = [0], 0, 1
    while head < len(queue):
        head += 1
        for _ in range(2):
            if made < count and rng.int(1, 100) <= 70:
                out.append(rng.int(-100, 100))
                queue.append(len(out) - 1)
                made += 1
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return out


def _line(rng, count):
    # `count` nodes in a straight line down the right side: the tree is `count` levels deep.
    out = []
    for _ in range(count):
        out += [rng.int(-100, 100), None]
    out.pop()
    return out


def random_tree(rng):
    return {"root": _random_tree(rng, 5000), "limit": rng.int(-300, 300)}


def deep_chain(rng):
    return {"root": _line(rng, 5000), "limit": rng.int(-1000, 1000)}


def full_tree(rng):
    # A complete tree written level by level has no gaps, so the list is just the values.
    return {"root": [rng.int(-100000, 100000) for _ in range(4095)], "limit": rng.int(-1000000, 1000000)}
