"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def powers_of_ten(rng):
    # Every number is a power of ten, so all of them share digit sum 1 and the best pair is the two largest.
    return {"nums": [10 ** rng.int(0, 9) for _ in range(N)]}


def digit_sum_nine(rng):
    # Every number here has digit sum 9, so one group holds the whole row.
    pool = [x for x in range(1, 5000) if sum(int(d) for d in str(x)) == 9]
    return {"nums": [pool[rng.int(0, len(pool) - 1)] for _ in range(N)]}
