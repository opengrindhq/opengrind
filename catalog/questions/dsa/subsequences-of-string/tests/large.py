"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def all_z(rng):
    return {"s": "z" * 16}


def z_then_y(rng):
    return {"s": "z" * 15 + "y"}
