"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_limits(rng):
    # 100,000 independent random limits across the full range.
    return {"max_heights": [rng.int(1, 1000000000) for _ in range(100000)]}


def mountain_limits(rng):
    # The limits already form a mountain: rising for 50,000 towers, then falling. The best row keeps them all.
    left = sorted(rng.sample(range(1, 1000000000), 50000))
    right = sorted(rng.sample(range(1, 1000000000), 50000), reverse=True)
    return {"max_heights": left + right}


def all_at_limit(rng):
    # Every limit is the largest allowed, so the whole row can be built at full height.
    return {"max_heights": [1000000000] * 100000}
