"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _digits(rng, n):
    return str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(n - 1))


def random_range(rng):
    # Two random 22-digit numbers, in order, with a random digit-sum band.
    a = _digits(rng, 22)
    b = _digits(rng, 22)
    lo, hi = sorted([a, b])
    min_sum = rng.int(1, 200)
    max_sum = rng.int(min_sum, 400)
    return {"num1": lo, "num2": hi, "min_sum": min_sum, "max_sum": max_sum}


def full_span(rng):
    # Every number from 1 up to 10^22, with every digit sum allowed: the answer is taken modulo 10^9 + 7.
    return {"num1": "1", "num2": "1" + "0" * 22, "min_sum": 1, "max_sum": 400}


def digit_heavy(rng):
    return {"num1": "1" + "0" * 21, "num2": "9" * 22, "min_sum": 100, "max_sum": 150}
