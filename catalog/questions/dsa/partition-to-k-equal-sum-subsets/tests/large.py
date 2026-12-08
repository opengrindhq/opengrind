"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_max(rng):
    return {"nums": [10000] * 16, "k": 4}


def random_sixteen(rng):
    return {"nums": [rng.int(1, 10000) for _ in range(16)], "k": 4}


def equal_groups(rng):
    # Four groups that each add up to 10,000, shuffled together, so the answer is always yes.
    items = []
    for _ in range(4):
        cuts = sorted(rng.sample(range(1, 10000), 3))
        bounds = [0] + cuts + [10000]
        items += [bounds[i + 1] - bounds[i] for i in range(4)]
    rng.shuffle(items)
    return {"nums": items, "k": 4}


def near_miss(rng):
    # The total divides by four, but every number is a multiple of 250 and the target, 5,125, is not.
    return {"nums": [3000] * 5 + [1000] * 3 + [500] * 2 + [250] * 6, "k": 4}
