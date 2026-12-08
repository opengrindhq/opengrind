"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 1_000_000


def random_mountain(rng):
    # The peak lands at a random place. Each side is a run of distinct values, rising or falling.
    peak = rng.int(1, N - 2)
    left = sorted(rng.sample(list(range(TOP)), peak))
    right = sorted(rng.sample(list(range(TOP)), N - 1 - peak), reverse=True)
    return {"arr": left + [TOP] + right}


def centered_mountain(rng):
    # The peak sits in the middle of the list.
    left = sorted(rng.sample(list(range(TOP)), N // 2))
    right = sorted(rng.sample(list(range(TOP)), N - 1 - N // 2), reverse=True)
    return {"arr": left + [TOP] + right}


def near_end_mountain(rng):
    # The peak is the second-last value, with one small value after it.
    left = sorted(rng.sample(list(range(TOP)), N - 2))
    return {"arr": left + [TOP, rng.int(0, 999)]}
