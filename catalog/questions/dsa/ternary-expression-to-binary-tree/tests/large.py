"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Every expression is a valid ternary expression of length 9997, which is the most a 10^4 limit allows."""

CONDITIONS = 2499


def random_ternary(rng):
    letters = "abcdefghijklmnopqrstuvwxyz"
    out = []
    stack = ["E"]
    made = 0
    while stack:
        item = stack.pop()
        if item != "E":
            out.append(item)
        elif made < CONDITIONS and rng.int(0, 2) > 0:
            made += 1
            out.append(letters[rng.int(0, 25)])
            stack.append("E")
            stack.append(":")
            stack.append("E")
            stack.append("?")
        else:
            out.append(letters[rng.int(0, 25)])
    return {"expression": "".join(out)}


def right_chain(rng):
    # Every false branch holds the next condition: a long run to the right.
    letters = "abcdefghijklmnopqrstuvwxyz"
    parts = []
    for _ in range(CONDITIONS):
        parts.append(letters[rng.int(0, 25)] + "?" + letters[rng.int(0, 25)] + ":")
    parts.append(letters[rng.int(0, 25)])
    return {"expression": "".join(parts)}


def left_chain(rng):
    # Every true branch holds the next condition: a long run to the left.
    letters = "abcdefghijklmnopqrstuvwxyz"
    conds = [letters[rng.int(0, 25)] for _ in range(CONDITIONS)]
    z = letters[rng.int(0, 25)]
    vals = [letters[rng.int(0, 25)] for _ in range(CONDITIONS)]
    return {"expression": "?".join(conds) + "?" + z + "".join(":" + v for v in reversed(vals))}
