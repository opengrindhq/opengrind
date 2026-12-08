"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX_VALUE = 10**9


def random_values(rng):
    return {"nums": [rng.int(1, MAX_VALUE) for _ in range(N)]}


def grouped_values(rng):
    # Each element sits on one of a few shifted lines (value minus position is fixed on each line),
    # so there are many good pairs.
    bases = [rng.int(1, MAX_VALUE - N) for _ in range(rng.int(3, 8))]
    return {"nums": [bases[rng.int(0, len(bases) - 1)] + i for i in range(N)]}


def one_big_group(rng):
    # Nearly every element sits on one shifted line, with a thousand stray values mixed in.
    base = rng.int(1, MAX_VALUE - N)
    nums = [base + i for i in range(N)]
    for _ in range(1000):
        nums[rng.int(0, N - 1)] = rng.int(1, MAX_VALUE)
    return {"nums": nums}


def all_max(rng):
    # Every value at the limit, so every pair is bad and the answer is the largest possible.
    return {"nums": [MAX_VALUE] * N}
