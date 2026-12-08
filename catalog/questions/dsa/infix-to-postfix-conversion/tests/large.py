"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

OPERANDS = "abcdefgh"
OPERATORS = "+-*/^"


def flat_nine(rng):
    # Five operands and four operators, no brackets: nine characters, the longest valid shape.
    text = OPERANDS[rng.int(0, 7)]
    for _ in range(4):
        text += OPERATORS[rng.int(0, 4)] + OPERANDS[rng.int(0, 7)]
    return {"expression": text}


def wrapped_nine(rng):
    # A bracketed pair, then two more operations: nine characters.
    a = OPERANDS[rng.int(0, 7)]
    b = OPERANDS[rng.int(0, 7)]
    c = OPERANDS[rng.int(0, 7)]
    d = OPERANDS[rng.int(0, 7)]
    text = "(" + a + OPERATORS[rng.int(0, 4)] + b + ")" + OPERATORS[rng.int(0, 4)] + c + OPERATORS[rng.int(0, 4)] + d
    return {"expression": text}
