"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def rising_large(rng):
    # Sorted values with many repeats: the answer is true, and the scan must reach the end.
    vals = [rng.int(-100_000, 100_000) for _ in range(N)]
    vals.sort()
    return {"nums": vals}


def random_large(rng):
    # Random values at the limits: almost every list is not monotonic.
    return {"nums": [rng.int(-100_000, 100_000) for _ in range(N)]}


def falling_then_bump(rng):
    # Falls all the way, then rises by one at the very last value: the answer is false.
    body = [rng.int(-100_000, 99_999) for _ in range(N - 1)]
    body.sort(reverse=True)
    body.append(body[-1] + 1)
    return {"nums": body}
