"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def near_limits(rng):
    # Both jugs are even, so every amount held is even; an odd target is never reachable, and the search
    # has to exhaust all reachable states before it can say so.
    return {"x": 2 * rng.int(450, 500), "y": 2 * rng.int(450, 500), "target": 2 * rng.int(0, 499) + 1}


def random_pair(rng):
    return {"x": rng.int(1, 1000), "y": rng.int(1, 1000), "target": rng.int(1, 1000)}
