"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""


def random_shuffle(rng):
    # 1,000 distinct values, so the two halves are as mixed as possible.
    return {"nums": rng.sample(range(1, 1001), 1000), "n": 500}


def all_ones_max(rng):
    return {"nums": [1] * 1000, "n": 500}


def ascending_max(rng):
    return {"nums": list(range(1, 1001)), "n": 500}
