"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_squares(rng):
    # Positions anywhere in the range, sides up to 4000: the total area stays far below 10^12.
    return {"squares": [[rng.int(0, 10**9), rng.int(0, 10**9), rng.int(1, 4000)] for _ in range(N)]}


def equal_sides(rng):
    # Every side is 4472, so the total area is 50,000 times 4472 squared, just under 10^12.
    return {"squares": [[rng.int(0, 10**9), rng.int(0, 10**9), 4472] for _ in range(N)]}


def thin_squares(rng):
    # Tiny squares spread over the whole range: many strips, most of them narrow.
    return {"squares": [[rng.int(0, 10**9), rng.int(0, 10**9), rng.int(1, 3)] for _ in range(N)]}
