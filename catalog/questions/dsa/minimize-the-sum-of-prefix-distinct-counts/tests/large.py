"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)]}


def all_distinct_row(rng):
    # Every value different, at the low end of the range: the answer is about 5 billion, past 32 bits.
    vals = list(range(-1_000_000_000, -1_000_000_000 + N))
    rng.shuffle(vals)
    return {"nums": vals}


def skewed_row(rng):
    # One value fills 60 percent of the row; the rest are random.
    vals = [1_000_000_000] * 60_000 + [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(40_000)]
    rng.shuffle(vals)
    return {"nums": vals}
