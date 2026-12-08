"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LIMIT = 10_000


def bits(rng, length):
    # A binary string of the given length with no leading zero.
    return "1" + "".join("1" if rng.int(0, 1) else "0" for _ in range(length - 1))


def all_ones(rng):
    return {"a": "1" * LIMIT, "b": "1"}


def random_equal(rng):
    return {"a": bits(rng, LIMIT), "b": bits(rng, LIMIT)}


def zero_and_ones(rng):
    return {"a": "0", "b": "1" * LIMIT}


def random_lengths(rng):
    return {"a": bits(rng, rng.int(1, LIMIT)), "b": bits(rng, rng.int(1, LIMIT))}
