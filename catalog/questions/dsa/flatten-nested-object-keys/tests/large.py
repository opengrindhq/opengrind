"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

DEPTH = 1000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def text_char(rng):
    # Printable ASCII other than the double quote and the backslash.
    c = rng.int(32, 124)
    if c >= 34:
        c += 1
    if c >= 92:
        c += 1
    return chr(c)


def leaf(rng):
    kind = rng.int(0, 5)
    if kind <= 2:
        return str(rng.int(-1000000000, 1000000000))
    if kind == 3:
        return '"' + "".join(text_char(rng) for _ in range(rng.int(0, 12))) + '"'
    return ["true", "false", "null"][rng.int(0, 2)]


def deep_chain(rng):
    # The top object and 999 nested ones, one inside the next; the only leaf is in the deepest.
    keys = [LETTERS[rng.int(0, 25)] + str(d % 10) for d in range(DEPTH - 1)]
    opening = "".join('{"%s":' % k for k in keys)
    return {"text": opening + '{"leaf":' + str(rng.int(-1000000000, 1000000000)) + "}" + "}" * (DEPTH - 1)}


def deep_comb(rng):
    # Every object holds one leaf, before or after the object nested in it.
    parts_open, parts_close = [], []
    for d in range(1, DEPTH):
        value = leaf(rng)
        if rng.int(0, 1):
            parts_open.append('{"x":%s,"a":' % value)
            parts_close.append("}")
        else:
            parts_open.append('{"a":')
            parts_close.append(',"x":%s}' % value)
    bottom = '{"x":' + leaf(rng) + "}"
    return {"text": "".join(parts_open) + bottom + "".join(reversed(parts_close))}


def wide_and_deep(rng):
    # 9000 leaves in the top object, with a chain 1000 deep in the middle of them.
    items = ['"w%d": %d' % (i, rng.int(-1000000000, 1000000000)) for i in range(9000)]
    chain = '"c":' + '{"c":' * (DEPTH - 2) + '{"end":"bottom"' + "}" * (DEPTH - 1)
    items.insert(4500, chain)
    return {"text": "{" + ", ".join(items) + "}"}


def random_tree(rng):
    # Random nesting up to 20 deep, 10^4 leaves, with some empty objects and loose spacing.
    spaces = ["", "", "", " ", "\n", "\t"]
    out = ["{"]
    counts = [0]
    leaves = 0
    while leaves < 10000:
        step = rng.int(0, 9)
        if step == 0 and len(counts) > 1:
            out.append(spaces[rng.int(0, 5)] + "}")
            counts.pop()
            continue
        sep = "," if counts[-1] else ""
        key = LETTERS[rng.int(0, 25)] + str(counts[-1])
        counts[-1] += 1
        out.append(sep + spaces[rng.int(0, 5)] + '"' + key + '"' + spaces[rng.int(0, 5)] + ":" + spaces[rng.int(0, 5)])
        if step == 1 and len(counts) < 20:
            out.append("{")
            counts.append(0)
        elif step == 2:
            out.append("{}")
        else:
            out.append(leaf(rng))
            leaves += 1
    out.append("}" * len(counts))
    return {"text": "".join(out)}
