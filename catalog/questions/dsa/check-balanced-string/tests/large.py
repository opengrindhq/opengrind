"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def large_random_digits(rng):
    return {"num": "".join(str(rng.int(0, 9)) for _ in range(N))}


def large_nines(rng):
    # Every digit is 9, so both sides add to the same total.
    return {"num": "9" * N}


def large_tens(rng):
    # Even positions all hold 1 and odd positions all hold 0: very unbalanced.
    return {"num": "10" * (N // 2)}
