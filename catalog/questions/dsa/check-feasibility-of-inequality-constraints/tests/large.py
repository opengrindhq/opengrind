"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
N = 100_000
OPS = ["<", "<=", ">", ">="]


def _holds(op, a, b):
    if op == "<":
        return a < b
    if op == "<=":
        return a <= b
    if op == ">":
        return a > b
    return a >= b


def _consistent(rng, count):
    # Hidden values decide which inequalities are true, so the whole list is satisfiable.
    vals = [rng.int(-10_000, 10_000) for _ in range(26)]
    out = []
    while len(out) < count:
        x = rng.int(0, 25)
        op = OPS[rng.int(0, 3)]
        if rng.int(0, 1) == 0:
            y = rng.int(0, 25)
            if _holds(op, vals[x], vals[y]):
                out.append(LETTERS[x] + " " + op + " " + LETTERS[y])
        else:
            c = rng.int(-10_000, 10_000)
            if _holds(op, vals[x], c):
                out.append(LETTERS[x] + " " + op + " " + str(c))
    return out


def consistent_row(rng):
    return {"constraints": _consistent(rng, N)}


def contradiction_row(rng):
    # Satisfiable inequalities plus a pair that can never both hold, so the answer is false.
    out = _consistent(rng, N - 2)
    out.append("a < b")
    out.append("b < a")
    rng.shuffle(out)
    return {"constraints": out}
