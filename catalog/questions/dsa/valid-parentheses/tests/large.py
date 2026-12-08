"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def balanced_row(rng):
    # Random nesting built with a pile: open or close at random, but never leave more open than characters left.
    opens = "([{"
    closes = {"(": ")", "[": "]", "{": "}"}
    pile, out = [], []
    while len(out) < N:
        remaining = N - len(out)
        if pile and (len(pile) >= remaining - 1 or rng.int(0, 2) == 0):
            out.append(closes[pile.pop()])
        else:
            c = opens[rng.int(0, 2)]
            pile.append(c)
            out.append(c)
    return {"s": "".join(out)}


def late_mismatch(rng):
    # A long balanced string whose final closer is swapped for the wrong kind, so only the last bracket breaks it.
    opens = "([{"
    closes = {"(": ")", "[": "]", "{": "}"}
    pile, out = [], []
    while len(out) < N:
        remaining = N - len(out)
        if pile and (len(pile) >= remaining - 1 or rng.int(0, 2) == 0):
            out.append(closes[pile.pop()])
        else:
            c = opens[rng.int(0, 2)]
            pile.append(c)
            out.append(c)
    wrong = {")": "]", "]": "}", "}": ")"}
    out[-1] = wrong[out[-1]]
    return {"s": "".join(out)}
