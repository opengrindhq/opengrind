"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100000


def random_codes(rng):
    return {"codes": [rng.int(32, 126) for _ in range(N)]}


def alternating_bounds(rng):
    # Lowest and highest printable codes, alternating: every character is at a limit.
    return {"codes": [32 if i % 2 == 0 else 126 for i in range(N)]}


def random_short(rng):
    n = rng.int(5, 12)
    return {"codes": [rng.int(32, 126) for _ in range(n)]}
