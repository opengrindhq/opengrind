"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    # A five by five grid where about one cell in five is blocked.
    return {"grid": [[0 if rng.int(0, 4) == 0 else 1 for _ in range(5)] for _ in range(5)]}


def open_five(rng):
    # Every cell open: the largest number of routes this size can have.
    return {"grid": [[1 for _ in range(5)] for _ in range(5)]}
