"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""


def random_mid(rng):
    return {"num": rng.int(2, 500_000)}


def random_high(rng):
    # Close to the upper limit, where the most steps are needed.
    return {"num": rng.int(900_000, 1_000_000)}
