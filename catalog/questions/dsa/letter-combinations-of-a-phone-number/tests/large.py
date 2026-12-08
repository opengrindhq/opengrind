"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

KEY_COUNT = 4


def random_four(rng):
    # Four digits anywhere from 2 to 9. Only 7 and 9 have four letters, so 256 words is the most any input gives.
    return {"digits": "".join(str(rng.int(2, 9)) for _ in range(KEY_COUNT))}


def busy_keys(rng):
    # Only 7, 8 and 9: the keys with four letters make the answer as long as it can get.
    return {"digits": "".join(str(rng.int(7, 9)) for _ in range(KEY_COUNT))}


def small_keys(rng):
    # Only 2, 3 and 4, which have three letters each: a different shape of large answer.
    return {"digits": "".join(str(rng.int(2, 4)) for _ in range(KEY_COUNT))}
