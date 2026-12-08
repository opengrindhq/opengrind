"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000
LOW, HIGH = -10_000, 10_000


def _sorted_distinct(rng):
    keys = set()
    while len(keys) < N:
        keys.add(rng.int(LOW, HIGH))
    return sorted(keys)


def _rotate(rng, values):
    k = rng.int(1, N - 1)
    return values[k:] + values[:k]


def random_rotated(rng):
    nums = _rotate(rng, _sorted_distinct(rng))
    return {"nums": nums, "target": nums[rng.int(0, N - 1)]}


def random_absent(rng):
    values = _sorted_distinct(rng)
    nums = _rotate(rng, values)
    present = set(values)
    target = rng.int(LOW, HIGH)
    while target in present:
        target = rng.int(LOW, HIGH)
    return {"nums": nums, "target": target}


def rotated_by_one(rng):
    # Rotated by a single place: the smallest value is now last, and the target is that smallest value.
    values = _sorted_distinct(rng)
    return {"nums": values[1:] + values[:1], "target": values[0]}
