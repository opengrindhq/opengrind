"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def long_row(rng):
    return {"grid": [[rng.int(1, 1_000_000_000) for _ in range(100_000)]]}


def square_grid(rng):
    return {"grid": [[rng.int(1, 1_000_000_000) for _ in range(316)] for _ in range(316)]}


def tall_column(rng):
    return {"grid": [[1_000_000_000] for _ in range(100_000)]}
