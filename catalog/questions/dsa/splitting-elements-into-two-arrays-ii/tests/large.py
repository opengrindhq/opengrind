"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def falling_values(rng):
    # Every value is different, and the list falls from the top of the allowed range.
    return {"nums": [1_000_000_000 - i for i in range(N)]}


def tie_heavy(rng):
    # Only three distinct values, so counts tie often and the length rule decides many placements.
    return {"nums": [rng.int(1, 3) for _ in range(N)]}
