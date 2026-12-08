"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_label(rng):
    return {"label": rng.int(1, 1_000_000)}


def top_label(rng):
    # Labels in the last stretch of the range: their paths run through about 20 rows.
    return {"label": rng.int(990_000, 999_999)}


def deep_label(rng):
    # Labels in row 20 and below, where the path is longest.
    return {"label": rng.int(524_288, 999_999)}
