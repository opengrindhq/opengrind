"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

COUNT = 1000


def _pick(rng, count, lo, hi):
    # 2 * count distinct cut points, sorted, paired up: disjoint ranges that each end before the next starts.
    points = sorted(rng.sample(range(lo, hi), 2 * count))
    return [[points[2 * k], points[2 * k + 1]] for k in range(count)]


def random_lists(rng):
    return {"first_list": _pick(rng, COUNT, 0, 1_000_000), "second_list": _pick(rng, COUNT, 0, 1_000_000)}


def disjoint_lists(rng):
    # Interleaved and never touching: every range of one list sits in a gap of the other.
    first = [[4 * k, 4 * k + 1] for k in range(COUNT)]
    second = [[4 * k + 2, 4 * k + 3] for k in range(COUNT)]
    return {"first_list": first, "second_list": second}


def one_wide_list(rng):
    # The second list is one range covering everything, so every range of the first list is shared.
    return {"first_list": _pick(rng, COUNT, 0, 1_000_000_000), "second_list": [[0, 1_000_000_000]]}
