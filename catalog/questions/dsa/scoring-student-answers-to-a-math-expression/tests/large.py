"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10000


def _rule_value(s):
    # Multiplication before addition, each kind read from left to right.
    total, term = 0, int(s[0])
    for i in range(1, len(s), 2):
        digit = int(s[i + 1])
        if s[i] == "*":
            term *= digit
        else:
            total += term
            term = digit
    return total + term


def _expression(rng, digits, operands):
    s = str(digits[rng.int(0, len(digits) - 1)])
    for _ in range(operands - 1):
        op = "+" if rng.int(0, 1) else "*"
        s += op + str(digits[rng.int(0, len(digits) - 1)])
    return s


def random_long(rng):
    # Sixteen random digits. Redraw until the rule value is within 0 to 1000, as the statement requires.
    while True:
        s = _expression(rng, list(range(10)), 16)
        if _rule_value(s) <= 1000:
            break
    return {"s": s, "answers": [rng.int(0, 1000) for _ in range(N)]}


def zero_heavy(rng):
    # Digits 0 to 3 make zeros and small values common, so many answers hit a reachable value.
    while True:
        s = _expression(rng, [0, 1, 2, 3], 16)
        if _rule_value(s) <= 1000:
            break
    return {"s": s, "answers": [rng.int(0, 12) for _ in range(N)]}


def overflow_limit(rng):
    # Fourteen nines multiply past the 32-bit range before the zero makes the product 0.
    return {"s": "9*" * 14 + "0+" + str(rng.int(1, 9)), "answers": [rng.int(0, 1000) for _ in range(N)]}
