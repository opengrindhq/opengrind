"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""


def random_pair_letters(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(1000))}


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(1000))}


def repeating_abc(rng):
    # abc repeated to 1000 letters, which leaves one extra a at the end.
    return {"s": ("abc" * 334)[:1000]}
