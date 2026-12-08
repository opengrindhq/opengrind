"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def deep_nest(rng):
    # 999 pairs wrapped one inside another around two letters: the length is exactly the limit.
    return {"s": "(" * 999 + "ab" + ")" * 999}


def random_brackets(rng):
    # Random letters and brackets that always close in the end. Depth never exceeds the characters left.
    out = []
    depth = 0
    for i in range(N):
        left = N - i
        if depth == left:
            out.append(")")
            depth -= 1
            continue
        roll = rng.int(0, 3)
        if roll == 0 and depth + 1 < left:
            out.append("(")
            depth += 1
        elif roll == 1 and depth > 0:
            out.append(")")
            depth -= 1
        else:
            out.append(chr(97 + rng.int(0, 25)))
    return {"s": "".join(out)}


def letters_only(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}
