"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_run(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def all_positive(rng):
    # Every number is positive, so no run can add to 0; a scan has to look at everything.
    return {"nums": [rng.int(1, 10_000) for _ in range(N)]}


def paired_shuffle(rng):
    # Each value appears once as itself and once negated, then shuffled: the whole array adds to 0.
    values = [rng.int(1, 10_000) for _ in range(N // 2)]
    nums = values + [-v for v in values]
    rng.shuffle(nums)
    return {"nums": nums}
