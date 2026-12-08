"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_spread(rng):
    return {"nums": [rng.int(-10**9, 10**9) for _ in range(N)]}


def tight_cluster(rng):
    # Almost every value sits in a narrow band; three far outliers are the ones the moves should remove.
    return {"nums": [rng.int(0, 1000) for _ in range(N - 3)] + [-10**9, 10**9, 10**9]}


def max_values(rng):
    # Every value at the top of the range: the gap is 0 however the moves are spent.
    return {"nums": [10**9] * N}
