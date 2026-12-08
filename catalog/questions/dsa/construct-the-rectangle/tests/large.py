"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_area(rng):
    return {"area": rng.int(1, 10_000_000)}


def near_max_area(rng):
    # Areas close to the limit: the widths to try run into the millions for a scan from 1 upward.
    return {"area": rng.int(9_500_000, 10_000_000)}
