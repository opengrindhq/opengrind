"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_string(rng):
    return {"sentence": "".join(chr(97 + rng.int(0, 25)) for _ in range(3000))}


def cycle_alphabet(rng):
    return {"sentence": "".join(chr(97 + i % 26) for i in range(3000))}


def all_z(rng):
    return {"sentence": "z" * 3000}
