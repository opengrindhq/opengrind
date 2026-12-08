"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 30_000


def monotone_groups(rng):
    # Groups rise with the item number and every relation points to a lower number, so an answer exists.
    m = rng.int(1, N)
    group = [i * m // N for i in range(N)]
    before = [rng.sample(range(i), min(rng.int(0, 2), i)) for i in range(N)]
    return {"n": N, "m": m, "group": group, "before_items": before}


def all_ungrouped(rng):
    # No item has a group, so each item is its own block and only the relations matter.
    before = [rng.sample(range(i), min(rng.int(0, 3), i)) for i in range(N)]
    return {"n": N, "m": 1, "group": [-1] * N, "before_items": before}


def random_mix(rng):
    # Groups are random, so the groups often contradict each other.
    m = rng.int(1, N)
    group = [rng.int(-1, m - 1) for _ in range(N)]
    before = [rng.sample(range(i), min(rng.int(0, 2), i)) for i in range(N)]
    return {"n": N, "m": m, "group": group, "before_items": before}
