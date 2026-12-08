"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

SIZE = 50


def random_grid(rng):
    return {"grid": [[rng.int(1, 100_000) for _ in range(SIZE)] for _ in range(SIZE)]}


def full_grid(rng):
    # Every cell at the top value: every rhombus of a given radius has the same sum.
    return {"grid": [[100_000] * SIZE for _ in range(SIZE)]}


def narrow_grid(rng):
    # Only three values to choose from, so many rhombi share a sum.
    return {"grid": [[rng.int(1, 3) for _ in range(37)] for _ in range(50)]}
