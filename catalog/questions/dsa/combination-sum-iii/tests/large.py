"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here. There are only nine digits, so these sit at the
edges of the input space rather than at a size limit."""


def random_small_k(rng):
    return {"k": rng.int(4, 5), "n": rng.int(25, 35)}


def top_of_range(rng):
    return {"k": 8, "n": 44}
