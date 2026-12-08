"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LIMIT = 2000


def let_chain(rng):
    # One let whose pairs each build on the one before, as long as the expression stays within the limit.
    expr = "(let v0 1"
    i = 0
    while True:
        piece = " v%d (add v%d %d)" % (i + 1, i, rng.int(1, 9))
        if len(expr) + len(piece) + len(" v%d)" % (i + 1)) > LIMIT:
            break
        expr += piece
        i += 1
    expr += " v%d)" % i
    return {"expression": expr}


def random_sum(rng):
    # A random tree of adds over small numbers and one name bound by an outer let.
    items = []
    for _ in range(120):
        if rng.int(0, 3) == 0:
            items.append("base")
        else:
            items.append(str(rng.int(-9, 9)))
    while len(items) > 1:
        i = rng.int(0, len(items) - 2)
        items[i:i + 2] = ["(add %s %s)" % (items[i], items[i + 1])]
    return {"expression": "(let base 5 " + items[0] + ")"}


def nested_lets(rng):
    # Lets nested as deep as the limit allows, each adding a small number to the one before.
    expr = "(let a0 1 "
    k = 0
    while True:
        piece = "(let a%d (add a%d %d) " % (k + 1, k, rng.int(1, 5))
        if len(expr) + len(piece) + k + 12 > LIMIT:
            break
        expr += piece
        k += 1
    expr += "a%d" % k + ")" * (k + 1)
    return {"expression": expr}
