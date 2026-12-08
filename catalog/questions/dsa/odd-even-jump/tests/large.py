"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 20_000


def random_wide(rng):
    return {"arr": [rng.int(0, 99_999) for _ in range(N)]}


def few_values(rng):
    # Only fifty distinct values, so there are many ties and the smallest index among equal values matters.
    return {"arr": [rng.int(0, 49) for _ in range(N)]}


def extremes(rng):
    # Only the two ends of the value range: every jump is a tie or a jump to the other end.
    return {"arr": [rng.int(0, 1) * 99_999 for _ in range(N)]}
