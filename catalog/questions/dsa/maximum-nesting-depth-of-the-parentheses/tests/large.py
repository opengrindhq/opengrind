"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 100
SYMBOLS = "0123456789+-*/"


def random_expression(rng):
    # A valid expression of exactly LENGTH characters. Each step keeps enough room left to close every
    # open pair, so the string always ends balanced.
    out = []
    depth = 0
    for i in range(LENGTH):
        left = LENGTH - i
        if depth == left:
            out.append(")")
            depth -= 1
            continue
        choices = ["symbol"]
        if depth + 1 <= left - 1:
            choices.append("open")
        if depth >= 1:
            choices.append("close")
        pick = choices[rng.int(0, len(choices) - 1)]
        if pick == "open":
            out.append("(")
            depth += 1
        elif pick == "close":
            out.append(")")
            depth -= 1
        else:
            out.append(SYMBOLS[rng.int(0, len(SYMBOLS) - 1)])
    return {"s": "".join(out)}


def deep_row(rng):
    # 49 pairs around one digit, then one more digit after them: the depth peaks at 49.
    return {"s": "(" * 49 + "7" + ")" * 49 + "0"}
