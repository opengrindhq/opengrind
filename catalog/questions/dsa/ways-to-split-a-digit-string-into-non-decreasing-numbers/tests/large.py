"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 3500


def random_digits(rng):
    return {"num": "".join(str(rng.int(1, 9)) for _ in range(N))}


def all_ones(rng):
    # Every cut gives numbers of the same length, so every split needs the text comparison.
    return {"num": "1" * N}


def zeros_and_ones(rng):
    # Mostly zeros: most cuts break the rules. The leading 1 keeps at least one list possible.
    return {"num": "1" + "".join(str(rng.int(0, 1)) for _ in range(N - 1))}
