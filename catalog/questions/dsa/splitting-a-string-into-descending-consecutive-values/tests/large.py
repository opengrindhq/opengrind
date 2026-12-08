"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20


def chain_digits(rng):
    # Consecutive numbers written back to back, cut at the length limit: often a true answer.
    value = rng.int(50, 99)
    text = ""
    while len(text) < N:
        text += str(value)
        value -= 1
    return {"s": text[:N]}


def random_digits(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(N))}


def zero_heavy(rng):
    # Mostly zeros and ones: many pieces start with zeros, so leading zeros matter.
    return {"s": "".join(str(rng.int(0, 2)) for _ in range(N))}
