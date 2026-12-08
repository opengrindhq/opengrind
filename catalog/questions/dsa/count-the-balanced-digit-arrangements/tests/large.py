"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 80


def random_digits(rng):
    # Random digits, nudged so the total is even: an odd total has no balanced arrangement at all.
    digits = [rng.int(0, 9) for _ in range(N)]
    if sum(digits) % 2:
        digits[-1] = (digits[-1] + 1) % 10
    return {"num": "".join(str(d) for d in digits)}


def zeros_then_nines(rng):
    # The count is huge here, so it has to be reduced modulo 10^9 + 7.
    return {"num": "0" * 40 + "9" * 40}


def spread_digits(rng):
    # Each digit appears eight times, in a repeating cycle.
    return {"num": "".join(str(i % 10) for i in range(N))}
