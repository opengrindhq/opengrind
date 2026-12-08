"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def subset_sums(values):
    sums = [0]
    for v in values:
        sums = sums + [s + v for s in sums]
    return sums


def random_array(rng):
    # Fifteen entries in [-600, 600]: every subset sum stays within the limit of 10,000.
    values = [rng.int(-600, 600) for _ in range(15)]
    sums = subset_sums(values)
    rng.shuffle(sums)
    return {"n": 15, "sums": sums}


def all_negative(rng):
    # Fifteen equal entries, so the sums repeat a lot and reach -9,990.
    sums = subset_sums([-666] * 15)
    rng.shuffle(sums)
    return {"n": 15, "sums": sums}
