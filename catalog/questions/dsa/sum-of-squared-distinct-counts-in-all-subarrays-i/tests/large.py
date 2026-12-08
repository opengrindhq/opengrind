"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

# Length 100, values up to 100, as the statement allows.


def random_hundred(rng):
    return {"nums": [rng.int(1, 100) for _ in range(100)]}


def small_values(rng):
    # Only the values 1 to 3 appear, so nearly every subarray repeats a value.
    return {"nums": [rng.int(1, 3) for _ in range(100)]}


def shuffled_hundred(rng):
    # Every value from 1 to 100 appears once, in a random order: no repeats at all.
    values = list(range(1, 101))
    rng.shuffle(values)
    return {"nums": values}
