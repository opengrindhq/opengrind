"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LETTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def random_seven(rng):
    # Seven letters. The first is at most E, so the name stays below FXSHRXW.
    first = LETTERS[rng.int(0, 4)]
    rest = "".join(LETTERS[rng.int(0, 25)] for _ in range(6))
    return {"column_title": first + rest}


def random_short(rng):
    # Any name of one to six letters is below FXSHRXW, because it has fewer places.
    length = rng.int(1, 6)
    return {"column_title": "".join(LETTERS[rng.int(0, 25)] for _ in range(length))}


def top_prefix(rng):
    # Seven letters at the very top of the range: FXSHRX followed by a letter up to W.
    return {"column_title": "FXSHRX" + LETTERS[rng.int(0, 22)]}
