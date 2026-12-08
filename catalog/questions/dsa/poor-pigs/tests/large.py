"""Generators for large tests. Each takes the harness's seeded `rng` and returns arguments by name."""


def max_buckets_few_rounds(rng):
    return {"buckets": 1000, "minutes_to_die": 100, "minutes_to_test": 100}


def random_typical(rng):
    die = rng.int(5, 20)
    test = rng.int(die, 100)
    buckets = rng.int(500, 999)
    return {"buckets": buckets, "minutes_to_die": die, "minutes_to_test": test}
