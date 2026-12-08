# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_row(rng):
    # Values spread over the whole allowed range, with a fixed bound wide enough for long runs.
    return {"arr": [rng.int(-10**9, 10**9) for _ in range(N)], "k": 500_000_000}


def rising_row(rng):
    # Sorted values 20,000 apart, so a run of about 5,000 values fits inside the bound.
    return {"arr": [i * 20_000 - 10**9 for i in range(N)], "k": 100_000_000}


def full_row(rng):
    # Every value at the largest allowed value: nothing needs removing.
    return {"arr": [10**9] * N, "k": 0}
