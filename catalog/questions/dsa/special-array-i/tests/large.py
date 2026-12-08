"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _alternating(rng):
    # Parities alternate; the starting parity is random.
    start = rng.int(0, 1)
    return [2 * rng.int(1, 50) if (i + start) % 2 == 0 else 2 * rng.int(1, 50) - 1 for i in range(N)]


def alternating_long(rng):
    # A special array of the full length, with random values.
    return {"nums": _alternating(rng)}


def one_break_long(rng):
    # A special array of the full length with one neighbouring pair copied, so two neighbours share a parity.
    nums = _alternating(rng)
    k = rng.int(1, N - 1)
    nums[k] = nums[k - 1]
    return {"nums": nums}


def all_ones_long(rng):
    # Every number is one: no pair differs in parity.
    return {"nums": [1] * N}
