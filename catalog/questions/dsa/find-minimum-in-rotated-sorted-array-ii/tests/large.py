"""Generators for the random and large tests. Each takes the harness's seeded `rng` and returns the arguments
by name. Expected outputs are computed by the build, never written here."""


def _rotated(values, k):
    # values is sorted ascending; move its first k values to the back.
    return values[k:] + values[:k]


def random_small(rng):
    n = rng.int(1, 12)
    values = sorted(rng.int(-5, 5) for _ in range(n))
    return {"nums": _rotated(values, rng.int(0, n - 1))}


def random_medium(rng):
    n = rng.int(200, 800)
    values = sorted(rng.int(-5000, 5000) for _ in range(n))
    return {"nums": _rotated(values, rng.int(0, n - 1))}


def random_max(rng):
    values = sorted(rng.int(-5000, 5000) for _ in range(5000))
    return {"nums": _rotated(values, rng.int(0, 4999))}


def max_mostly_equal(rng):
    # 4999 zeros and one 1: every comparison with the last value is a tie for most of the list.
    values = [0] * 4999 + [1]
    return {"nums": _rotated(values, rng.int(1, 4998))}
