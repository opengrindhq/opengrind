"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 5000


def random_row(rng):
    return {"arr": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def full_row(rng):
    # Every value at the limit: the gap is 0, the answer is even.
    return {"arr": [1_000_000_000] * N}


def odd_row(rng):
    # Random values, plus the two ends of the range so the largest gap is 999,999,999, which is odd.
    values = [rng.int(1, 1_000_000_000) for _ in range(N - 2)]
    values += [1, 1_000_000_000]
    rng.shuffle(values)
    return {"arr": values}
