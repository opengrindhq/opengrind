"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 50_000
ELEMENTS = "CHO"


def random_formula(rng):
    parts = []
    for _ in range(N):
        parts.append(ELEMENTS[rng.int(0, 2)])
        d = rng.int(0, 9)
        if d:
            parts.append(str(d))
    return {"formula": "".join(parts)}


def max_formula(rng):
    # Every atom at the largest multiplier, 100,000 characters long.
    return {"formula": "O9" * N}


def bare_formula(rng):
    # Two symbols with no digits, repeated to the length limit.
    return {"formula": "CH" * N}
