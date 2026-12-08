"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

TOTAL = 10000


def random_valid(rng):
    # Each step opens or closes a bracket. A close is only allowed when something is open, and the counts end balanced.
    half = TOTAL // 2
    opened = 0
    depth = 0
    chars = []
    for _ in range(TOTAL):
        if depth == 0 or (opened < half and rng.int(0, 1) == 0):
            chars.append("(")
            opened += 1
            depth += 1
        else:
            chars.append(")")
            depth -= 1
    return {"seq": "".join(chars)}


def deep_nest(rng):
    return {"seq": "(" * (TOTAL // 2) + ")" * (TOTAL // 2)}


def repeated_pairs(rng):
    return {"seq": "()" * (TOTAL // 2)}
