"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def top_middle(rng):
    # The largest sizes with a middle cost: the count is far above the modulus.
    return {"n": 50, "m": 100, "k": 25}


def strictly_rising(rng):
    # Every element is a new best, so the cost equals n.
    return {"n": 50, "m": 100, "k": 50}


def random_case(rng):
    n = rng.int(1, 50)
    return {"n": n, "m": rng.int(1, 100), "k": rng.int(0, n)}
