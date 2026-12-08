"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mixed(rng):
    # Operands with random groups opened and closed around them; the nesting stays shallow.
    terms = 30000
    out = []
    depth = 0
    for i in range(terms):
        if rng.int(0, 2) == 0:
            out.append("(")
            depth += 1
        out.append("1" if rng.int(0, 1) == 1 else "0")
        while depth > 0 and rng.int(0, 2) == 0:
            out.append(")")
            depth -= 1
        if i < terms - 1:
            out.append("&" if rng.int(0, 1) == 0 else "|")
    out.append(")" * depth)
    return {"expression": "".join(out)}


def deep_nest(rng):
    # Each level wraps everything so far in one more pair of parentheses.
    levels = 24000
    out = ["(" * levels, "1"]
    for _ in range(levels):
        out.append(")" + ("&" if rng.int(0, 1) == 0 else "|") + ("1" if rng.int(0, 1) == 1 else "0"))
    return {"expression": "".join(out)}


def flat_alternating(rng):
    # Operands 1 and 0 alternate, and the operators follow a fixed pattern, with no parentheses.
    out = []
    for i in range(49999):
        out.append(("1" if i % 2 == 0 else "0") + ("&" if i % 3 == 0 else "|"))
    out.append("1")
    return {"expression": "".join(out)}
