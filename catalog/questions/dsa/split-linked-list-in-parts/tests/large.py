"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def long_list(rng):
    # The longest list the statement allows, split into the most parts it allows.
    return {"head": [rng.int(0, 1000) for _ in range(1000)], "k": 50}


def random_large(rng):
    # A full list of random values, split into a random number of parts.
    return {"head": [rng.int(0, 1000) for _ in range(1000)], "k": rng.int(2, 50)}


def one_part(rng):
    # A full list asked for as one part: the whole list comes back unchanged.
    return {"head": [rng.int(0, 1000) for _ in range(1000)], "k": 1}
