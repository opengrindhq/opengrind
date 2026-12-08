"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_shallow(rng):
    # Nodes get zero, one or two children, never more than ten levels down, and at most 1,500 nodes.
    return {"s": write_tree(rng, max_depth=10, budget=1500, complete=False)}


def perfect_tree(rng):
    # A complete tree, eleven levels, 2,047 nodes, random values.
    return {"s": write_tree(rng, max_depth=11, budget=2047, complete=True)}


def write_tree(rng, max_depth, budget, complete):
    # Writes the tree in string order without recursion. Pending items are either a token to write
    # or a depth, meaning a node to write.
    parts = []
    made = 1
    pending = [0]
    while pending:
        item = pending.pop()
        if isinstance(item, str):
            parts.append(item)
            continue
        depth = item
        parts.append(str(rng.int(-999, 999)))
        if depth + 1 < max_depth and made < budget:
            if complete:
                left, right = True, True
            else:
                choice = rng.int(0, 3)
                left = choice in (1, 3)
                right = choice in (2, 3)
            needed = int(left) + int(right)
            if made + needed > budget:
                left, right = False, False
            made += int(left) + int(right)
        else:
            left, right = False, False
        tokens = []
        if left:
            tokens += ["(", depth + 1, ")"]
        elif right:
            tokens += ["(", ")"]
        if right:
            tokens += ["(", depth + 1, ")"]
        pending.extend(reversed(tokens))
    return "".join(parts)
