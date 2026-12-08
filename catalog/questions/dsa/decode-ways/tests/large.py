"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _digits(rng, n):
    # Mostly digits 3 to 9, which can only stand alone, with a sprinkling of 1s that can pair with the next digit.
    out = []
    for _ in range(n):
        out.append("1" if rng.int(0, 9) == 0 else "3456789"[rng.int(0, 6)])
    return "".join(out)


def random_mid(rng):
    return {"s": _digits(rng, 60)}


def random_max(rng):
    return {"s": _digits(rng, N)}


def ones_run(rng):
    # Forty-four ones: every cut into ones and pairs is valid, so the count is the 45th Fibonacci number.
    return {"s": "1" * 44}


def ten_pairs(rng):
    # Fifty "10" pieces: each zero must pair with the one before it, so there is exactly one way to cut it.
    return {"s": "10" * 50}
