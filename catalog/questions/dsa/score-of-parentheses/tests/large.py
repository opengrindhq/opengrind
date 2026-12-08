"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def deep_nest(rng):
    # 25 pairs wrapped one inside another, around the innermost bare pair.
    return {"s": "(" * 25 + ")" * 25}


def random_balanced(rng):
    # Random brackets that always close in the end. Depth never exceeds the characters left.
    out, depth = [], 0
    for i in range(N):
        left = N - i
        if depth == left:
            out.append(")")
            depth -= 1
        elif depth == 0:
            out.append("(")
            depth += 1
        elif rng.int(0, 1) == 0 and depth + 1 < left:
            out.append("(")
            depth += 1
        else:
            out.append(")")
            depth -= 1
    return {"s": "".join(out)}


def flat_long(rng):
    return {"s": "()" * 25}
