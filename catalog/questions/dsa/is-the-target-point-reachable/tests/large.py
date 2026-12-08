"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 1_000_000_000


def random_pair(rng):
    return {"target_x": rng.int(1, LIMIT), "target_y": rng.int(1, LIMIT)}


def power_of_two_factor(rng):
    # Both coordinates are multiples of the same power of two, up to the limit.
    factor = 2 ** rng.int(0, 29)
    top = LIMIT // factor
    return {"target_x": factor * rng.int(1, top), "target_y": factor * rng.int(1, top)}


def odd_factor(rng):
    # Both coordinates are multiples of 3, so they always share an odd factor.
    return {"target_x": 3 * rng.int(1, LIMIT // 3), "target_y": 3 * rng.int(1, LIMIT // 3)}
