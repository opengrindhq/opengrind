"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LIMIT = 2_147_483_647


def random_num(rng):
    return {"num": rng.int(0, LIMIT)}


def near_limit(rng):
    # Within a million of the largest allowed value.
    return {"num": LIMIT - rng.int(0, 999_999)}
