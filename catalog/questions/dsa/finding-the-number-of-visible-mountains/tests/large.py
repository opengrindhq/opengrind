# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    return {"peaks": [[rng.int(1, 100_000), rng.int(1, 100_000)] for _ in range(N)]}


def rising_row(rng):
    # Peaks march right one step at a time with height 1, so no base lies inside another.
    return {"peaks": [[i + 1, 1] for i in range(N)]}


def full_row(rng):
    # Every peak identical at the limit: every copy hides the others.
    return {"peaks": [[100_000, 100_000] for _ in range(N)]}
