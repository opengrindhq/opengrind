"""Generators for the random and maximum-length tests. Each takes the harness's seeded `rng`
(catalog/schema/rng.py) and returns the arguments by name. Expected outputs are computed by the build, never
written here. Every expression starts and ends with a number, with one operator between numbers."""


def _join(numbers, rng, ops):
    parts = []
    for i, num in enumerate(numbers):
        parts.append(num)
        if i < len(numbers) - 1:
            parts.append(ops[rng.int(0, len(ops) - 1)])
    return "".join(parts)


def max_length_sum(rng):
    # Seven two-digit numbers and six operators: exactly 20 characters. Only + and - keep the values small.
    numbers = [str(rng.int(10, 99)) for _ in range(7)]
    return {"expression": _join(numbers, rng, "+-")}


def max_length_mixed(rng):
    # Nine single digits from 0 to 3 and one two-digit number: exactly 20 characters, with products that
    # still fit in a 32-bit integer.
    numbers = [str(rng.int(0, 3)) for _ in range(9)]
    numbers.insert(rng.int(0, 9), str(rng.int(10, 19)))
    return {"expression": _join(numbers, rng, "+-*")}


def random_expr(rng):
    # Two to eight single digits with any operators: short enough that every value fits in 32 bits.
    count = rng.int(2, 8)
    numbers = [str(rng.int(0, 9)) for _ in range(count)]
    return {"expression": _join(numbers, rng, "+-*")}
