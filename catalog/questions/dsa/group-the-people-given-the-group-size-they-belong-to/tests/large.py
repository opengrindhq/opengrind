"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_groups(rng):
    # Cut the people into groups of random sizes. Each group of size s adds s copies of s, so every size
    # appears a whole number of times and the input always has a valid split.
    sizes = []
    remaining = N
    while remaining:
        s = rng.int(1, min(remaining, 12))
        sizes += [s] * s
        remaining -= s
    rng.shuffle(sizes)
    return {"group_sizes": sizes}


def one_group(rng):
    return {"group_sizes": [N] * N}


def singletons(rng):
    return {"group_sizes": [1] * N}
