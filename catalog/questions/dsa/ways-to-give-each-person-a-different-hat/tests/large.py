"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_ten(rng):
    return {"hats": [rng.sample(list(range(1, 41)), rng.int(1, 40)) for _ in range(10)]}


def all_hats(rng):
    # Every person accepts every hat: the count is 40 * 39 * ... * 31, far past the modulus.
    return {"hats": [list(range(1, 41)) for _ in range(10)]}


def tight_ten(rng):
    return {"hats": [rng.sample(list(range(1, 11)), rng.int(1, 10)) for _ in range(10)]}


def nine_hats(rng):
    # Ten people can never take ten different hats out of nine.
    return {"hats": [rng.sample(list(range(1, 10)), rng.int(1, 9)) for _ in range(10)]}
