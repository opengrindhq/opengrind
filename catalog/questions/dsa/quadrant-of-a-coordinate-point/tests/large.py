"""Generator for the large tests. Takes the harness's seeded rng and returns the arguments by name."""


def random_point(rng):
    return {"x": rng.int(-10000, 10000), "y": rng.int(-10000, 10000)}
