"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
RUN = 90_000


def random_row(rng):
    return {"arr": [rng.int(1, 100_000_000) for _ in range(N)]}


def switching_row(rng):
    # A long run that alternates two values, then random values. Every start in the run extends far.
    a = rng.int(1, 50_000_000)
    b = a + rng.int(1, 50_000_000)
    prefix = [a if i % 2 == 0 else b for i in range(RUN)]
    tail = [rng.int(1, 100_000_000) for _ in range(N - RUN)]
    return {"arr": prefix + tail}


def equal_row(rng):
    # Every value at the limit: the whole array is one switching run.
    return {"arr": [100_000_000] * N}
