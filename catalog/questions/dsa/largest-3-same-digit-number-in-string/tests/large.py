"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_digits(rng):
    # A thousand random digits: a few good blocks by chance, and the largest one is what counts.
    return {"num": "".join(str(rng.int(0, 9)) for _ in range(1000))}


def alternating(rng):
    # Two digits taking turns: every block of three has a 1 and a 2 in it, so there is no answer.
    return {"num": "12" * 500}


def long_nines(rng):
    # Five hundred 3s, then five hundred 9s: the largest good block is 999.
    return {"num": "3" * 500 + "9" * 500}
