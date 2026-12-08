"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _round_trip(tree):
    return {"calls": ["Codec", "serialize", "Codec", "deserialize"], "inputs": [[], [tree], [], [{"from": 1}]]}


def _random_tree(rng, nodes, percent):
    # Level order with gaps: each node that exists gets two child slots, filled with a node with the given
    # chance until the node count is reached. Trailing gaps are dropped, as the format allows.
    out = [rng.int(-1000, 1000)]
    made = 1
    i = 0
    while i < len(out):
        if out[i] is not None:
            for _ in range(2):
                if made < nodes and rng.int(1, 100) <= percent:
                    out.append(rng.int(-1000, 1000))
                    made += 1
                else:
                    out.append(None)
        i += 1
    while out and out[-1] is None:
        out.pop()
    return out


def deep_chain(rng):
    # 9,000 nodes in one line going left: each node's left child is the next node, its right child is a gap.
    values = [rng.int(-1000, 1000) for _ in range(9000)]
    tree = [values[0]]
    for v in values[1:]:
        tree.append(v)
        tree.append(None)
    while tree and tree[-1] is None:
        tree.pop()
    return _round_trip(tree)


def full_random(rng):
    return _round_trip(_random_tree(rng, 10000, 70))


def medium_random(rng):
    return _round_trip(_random_tree(rng, 300, 60))
