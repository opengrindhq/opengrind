"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _rows(rng, n, symbols):
    return ["".join(symbols[rng.int(0, len(symbols) - 1)] for _ in range(n)) for _ in range(n)]


def full_slash(rng):
    # Every cell holds a slash: the lines run in parallel and cut the square into many small regions.
    return {"grid": ["/" * 30 for _ in range(30)]}


def full_backslash(rng):
    return {"grid": ["\\" * 30 for _ in range(30)]}


def random_30(rng):
    # Lines and open cells mixed at random across the largest square.
    return {"grid": _rows(rng, 30, ["/", "\\", " ", " "])}


def random_9(rng):
    return {"grid": _rows(rng, 9, ["/", "\\", " "])}
