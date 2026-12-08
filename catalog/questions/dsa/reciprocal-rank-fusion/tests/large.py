# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_fusion(rng):
    pool = [f"doc{i}" for i in range(15_000)]
    rankings = [rng.sample(pool, 10_000) for _ in range(20)]
    return {"rankings": rankings, "k": 60}


def two_long_lists(rng):
    ids = [f"item{i}" for i in range(100_000)]
    first = rng.sample(ids, 100_000)
    second = rng.sample(ids, 100_000)
    return {"rankings": [first, second], "k": 1000}
