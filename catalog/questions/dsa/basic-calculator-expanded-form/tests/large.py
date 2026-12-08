"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 250


def _names(rng, count):
    names, seen = [], set()
    while len(names) < count:
        name = "".join(chr(rng.int(97, 122)) for _ in range(rng.int(1, 3)))
        if name not in seen:
            seen.add(name)
            names.append(name)
    return names


def _chunk(rng, names, depth):
    roll = rng.int(0, 9)
    if depth < 2 and roll < 2:
        return "( " + _sum(rng, names, depth + 1) + " )"
    if roll < 6:
        return names[rng.int(0, len(names) - 1)]
    return str(rng.int(0, 9))


def _product(rng, names, depth):
    return " * ".join(_chunk(rng, names, depth) for _ in range(rng.int(1, 3)))


def _sum(rng, names, depth):
    text = _product(rng, names, depth)
    for _ in range(rng.int(0, 2)):
        text += (" + " if rng.int(0, 1) else " - ") + _product(rng, names, depth)
    return text


def _expression(rng, names):
    text = _product(rng, names, 0)
    while True:
        op = " + " if rng.int(0, 1) else " - "
        piece = _product(rng, names, 0)
        if len(text) + len(op) + len(piece) > LIMIT:
            return text
        text += op + piece


def long_random(rng):
    # A full-length expression over six names, three of them known.
    names = _names(rng, 6)
    known = names[:3]
    return {
        "expression": _expression(rng, names),
        "evalvars": known,
        "evalints": [rng.int(-3, 3) for _ in known],
    }


def hundred_names(rng):
    # The most known variables allowed, with a few names left unknown in the expression.
    names = _names(rng, 120)
    known = names[:100]
    return {
        "expression": _expression(rng, names),
        "evalvars": known,
        "evalints": [rng.int(-3, 3) for _ in known],
    }
