"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def top_corner(rng):
    # Both limits close to the top, so the run of small values is cut short and the rest comes from above k.
    return {"n": 50, "k": 49}


def wide_row(rng):
    # The set is long and k is large, so about half the set comes from the small run and the rest from k upward.
    return {"n": 49, "k": 50}


def small_k(rng):
    # A tiny k leaves almost no small run, so nearly the whole set is taken from k upward.
    return {"n": 50, "k": 2}
