"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def right_nested(rng):
    # Five thousand numbers, then one operator for each gap: the expression nests as deep as it can.
    numbers = [str(rng.int(-200, 200)) for _ in range(5000)]
    return {"tokens": numbers + ["+"] * 4999}


def long_random(rng):
    # Each step combines the running value with one small operand. The values stay small, and every
    # divisor is nonzero.
    tokens = [str(rng.int(-200, 200))]
    for _ in range(4000):
        kind = rng.int(0, 3)
        if kind == 0:
            tokens += [str(rng.int(-200, 200)), "+"]
        elif kind == 1:
            tokens += [str(rng.int(-200, 200)), "-"]
        elif kind == 2:
            tokens += [str(rng.int(-1, 1)), "*"]
        else:
            tokens += [str(rng.int(2, 3) * (1 if rng.int(0, 1) == 0 else -1)), "/"]
    return {"tokens": tokens}
