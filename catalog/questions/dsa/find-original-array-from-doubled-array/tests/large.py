"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def doubled_large(rng):
    # Fifty thousand original values, each with its double, shuffled together: the largest doubled list.
    originals = [rng.int(0, 50_000) for _ in range(50_000)]
    changed = originals + [2 * x for x in originals]
    rng.shuffle(changed)
    return {"changed": changed}


def odd_length(rng):
    # A doubled list with one extra value: the length is odd, so no original exists.
    originals = [rng.int(0, 50_000) for _ in range(49_999)]
    changed = originals + [2 * x for x in originals] + [rng.int(0, 100_000)]
    rng.shuffle(changed)
    return {"changed": changed}


def many_zeros(rng):
    # A hundred thousand zeros: every value is the same, and each zero doubles to zero.
    return {"changed": [0] * 100_000}
