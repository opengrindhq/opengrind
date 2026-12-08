"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_sneaky(rng):
    # Every value from 0 to 99 once, plus two random values that repeat.
    values = list(range(100)) + rng.sample(list(range(100)), 2)
    rng.shuffle(values)
    return {"nums": values}


def top_and_bottom(rng):
    # The two repeats sit at the ends of the value range, 0 and 99.
    values = list(range(100)) + [0, 99]
    rng.shuffle(values)
    return {"nums": values}


def sorted_with_twins(rng):
    # The same length, but already in order, so the repeats sit side by side.
    twins = rng.sample(list(range(100)), 2)
    return {"nums": sorted(list(range(100)) + twins)}
