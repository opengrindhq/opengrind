"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _random_parties(rng, n):
    return "".join("R" if rng.int(0, 1) == 0 else "D" for _ in range(n))


def random_mid(rng):
    return {"senate": _random_parties(rng, rng.int(40, 400))}


def random_max(rng):
    return {"senate": _random_parties(rng, 10000)}


def alternating_max(rng):
    return {"senate": "RD" * 5000}


def split_max(rng):
    # Five thousand Radiant senators in a block, then five thousand Dire ones.
    return {"senate": "R" * 5000 + "D" * 5000}


def skew_max(rng):
    # One Dire senator in front of a long block of Radiant ones.
    return {"senate": "D" + "R" * 9999}
