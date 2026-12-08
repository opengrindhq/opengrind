"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LARGEST = 10**18 - 1


def random_range(rng):
    # Two random numbers with up to 18 digits, put in order as the two ends of the range.
    a = rng.int(1, LARGEST)
    b = rng.int(1, LARGEST)
    return {"left": str(min(a, b)), "right": str(max(a, b))}


def full_span(rng):
    # The whole allowed range: every square root with up to 9 digits has to be considered.
    return {"left": "1", "right": str(LARGEST)}
