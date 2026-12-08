"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHA = "abcdefghijklmnopqrstuvwxyz"


def _pick(rng, n, alphabet):
    return "".join([alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(n)])


def few_letters(rng):
    # Three letters only: most letters repeat, so the piece stays short.
    return {"s": _pick(rng, 100, "abc")}


def wide_letters(rng):
    return {"s": _pick(rng, 100, ALPHA)}


def runs(rng):
    # Short runs of one letter, each run a random letter of its own.
    out = []
    while len(out) < 100:
        ch = ALPHA[rng.int(0, 25)]
        for _ in range(rng.int(1, 4)):
            if len(out) < 100:
                out.append(ch)
    return {"s": "".join(out)}
