"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_counts(rng):
    return {"a": rng.int(0, 100), "b": rng.int(0, 100), "c": rng.int(0, 100)}


def big_random(rng):
    # All three counts at or near the limit, so the answer is close to the longest possible.
    return {"a": rng.int(90, 100), "b": rng.int(90, 100), "c": rng.int(90, 100)}


def big_skewed(rng):
    # One letter is plentiful and the other two are scarce, so the answer depends on the scarce letters.
    return {"a": 100, "b": rng.int(0, 5), "c": rng.int(90, 100)}
