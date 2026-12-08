"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def random_spread(rng):
    # A thousand possible values, so repeats come early and the window keeps shrinking.
    return {"nums": [rng.int(1, 1000) for _ in range(N)], "k": rng.int(20, 60)}


def all_distinct(rng):
    # Every value is different, so the whole array is good: the answer is its full length.
    return {"nums": rng.sample(range(1, 10**9 + 1), N), "k": 1}


def few_values(rng):
    # Only three values, so good windows stay long and every start position scans far.
    return {"nums": [rng.int(1, 3) for _ in range(N)], "k": rng.int(30000, 40000)}
