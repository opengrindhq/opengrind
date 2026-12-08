"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def deep_chain(rng):
    n = 10_000
    return {"s": "(" * n + ")" * n}


def wide_star(rng):
    return {"s": "(" + "()" * 9_999 + ")"}


def random_tree(rng):
    n = 10_000
    parts = ["("]
    depth = 1
    opened = 1
    while opened < n:
        if depth > 1 and rng.int(0, 2) == 0:
            parts.append(")")
            depth -= 1
        else:
            parts.append("(")
            depth += 1
            opened += 1
    parts.append(")" * depth)
    return {"s": "".join(parts)}
