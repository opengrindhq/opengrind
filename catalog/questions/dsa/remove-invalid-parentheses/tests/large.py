"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abc"


def mixed(rng):
    # 25 characters of letters and parentheses, with at most 20 parentheses.
    out = []
    parens = 0
    for _ in range(25):
        if parens < 20 and rng.int(0, 2) > 0:
            out.append("()"[rng.int(0, 1)])
            parens += 1
        else:
            out.append(LETTERS[rng.int(0, 2)])
    return {"s": "".join(out)}


def parens_only(rng):
    # The most parentheses allowed, shuffled among five letters: the largest search space.
    chars = ["("] * 10 + [")"] * 10 + ["a", "b", "c", "d", "e"]
    rng.shuffle(chars)
    return {"s": "".join(chars)}
