"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_row(rng):
    return {"row_index": rng.int(0, 33)}


def near_bottom(rng):
    return {"row_index": rng.int(30, 33)}
