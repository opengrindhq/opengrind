"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def large_prime(rng):
    # A prime just under the limit: a check that tries every candidate has to run all the way.
    return {"num": 99999989}


def large_composite(rng):
    # A highly composite number near the limit, so the answer is false for a reason a shortcut could miss.
    return {"num": 73513440}


def large_random(rng):
    return {"num": rng.int(10_000_000, 99_999_999)}
