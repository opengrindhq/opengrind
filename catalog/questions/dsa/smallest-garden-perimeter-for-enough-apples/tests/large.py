"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def limit_apples(rng):
    # The largest count the statement allows.
    return {"needed_apples": 10**15}


def exact_apples(rng):
    # Exactly the apples inside a side of 100,000: a plot that is just big enough, not one more apple needed.
    return {"needed_apples": 500_015_000_100_000}


def random_apples(rng):
    # Random counts in the top range, where the answer is large.
    return {"needed_apples": rng.int(10**14, 10**15)}
