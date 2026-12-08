"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**9
N = 50_000


def small_intervals(rng):
    count = rng.int(1, 7)
    entries = []
    for _ in range(count):
        left = rng.int(1, 15)
        right = rng.int(left, min(15, left + rng.int(0, 6)))
        entries.append([left, right, rng.int(1, 20)])
    return {"intervals": entries}


def big_random(rng):
    # Short intervals scattered across the whole range, with weights up to the limit.
    entries = []
    for _ in range(N):
        left = rng.int(1, LIMIT)
        right = rng.int(left, min(LIMIT, left + 10**6))
        entries.append([left, right, rng.int(1, LIMIT)])
    return {"intervals": entries}


def big_overlap(rng):
    # Long intervals that nearly all overlap each other, so very few picks can be made together.
    entries = []
    for _ in range(N):
        left = rng.int(1, 10**6)
        right = rng.int(5 * 10**8, LIMIT)
        entries.append([left, right, rng.int(1, LIMIT)])
    return {"intervals": entries}


def big_disjoint(rng):
    # One short interval in each 20,000-wide slot, so no two intervals ever touch.
    entries = []
    for i in range(N):
        left = 1 + 20_000 * i + rng.int(0, 5000)
        right = left + rng.int(0, 1000)
        entries.append([left, right, rng.int(1, LIMIT)])
    return {"intervals": entries}
