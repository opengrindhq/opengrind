"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _four_digit_revision(rng):
    # Always four characters: two leading zeros and a value from 10 to 99.
    return "00" + str(rng.int(10, 99))


def random_long(rng):
    # 99 revisions per version: about 500 characters each, and the two versions differ at random.
    first = ".".join(_four_digit_revision(rng) for _ in range(99))
    second = ".".join(_four_digit_revision(rng) for _ in range(99))
    return {"version1": first, "version2": second}


def long_equal(rng):
    # The same revisions, with a leading zero added to each of them and three zero revisions at the end.
    parts = [str(rng.int(10, 99)) for _ in range(99)]
    return {"version1": ".".join(parts), "version2": ".".join("0" + p for p in parts) + ".0.0.0"}
