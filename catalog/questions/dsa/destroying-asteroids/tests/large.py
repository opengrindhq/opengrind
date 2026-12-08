"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX = 100_000


def ones_then_big(rng):
    # The planet starts at 1 and meets 99,999 asteroids of mass 1: it reaches 100,000 just before the last one.
    return {"mass": 1, "asteroids": [1] * 99_999 + [MAX]}


def just_short(rng):
    # One unit short: the planet reaches 99,999 and then cannot take the 100,000.
    return {"mass": 1, "asteroids": [1] * 99_998 + [MAX]}


def all_max(rng):
    # Everything at the limit: the planet ends near 10^10, so the running mass needs 64 bits.
    return {"mass": MAX, "asteroids": [MAX] * N}


def random_field(rng):
    return {
        "mass": rng.int(1, 50),
        "asteroids": [rng.int(1, MAX) for _ in range(N)],
    }
