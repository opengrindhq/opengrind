"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
MOD = 1_000_000_000


def random_row(rng):
    # Distinct values: a random start plus steps of 7919, which never repeat below MOD.
    base = rng.int(0, MOD - 1)
    vals = [(base + i * 7919) % MOD for i in range(N)]
    rng.shuffle(vals)
    return {"a": vals}


def rising_row(rng):
    # Distinct and rising, so the answers sit next to the ends.
    return {"a": [i * 10_000 for i in range(N)]}


def shuffled_wide(rng):
    # Evenly spaced values from 0 up to about 790 million, in shuffled order.
    vals = [(i * 7919) % MOD for i in range(N)]
    rng.shuffle(vals)
    return {"a": vals}
