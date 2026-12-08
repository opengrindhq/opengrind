"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LENGTH = 400


def random_letters(rng):
    return {"target": "".join(chr(97 + rng.int(0, 25)) for _ in range(LENGTH))}


def all_z(rng):
    return {"target": "z" * LENGTH}


def alternating(rng):
    return {"target": "za" * (LENGTH // 2)}
