"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def _widths(rng):
    return [rng.int(2, 10) for _ in range(26)]


def _letters(rng, count):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(count))


def exact_fill(rng):
    # Twenty letters of 5 pixels fill a line exactly; the twenty-first starts the next line.
    return {"widths": [5] * 26, "s": "b" * 21}


def one_strip_trap(rng):
    # Fifteen letters of 7 pixels: the first line holds fourteen.
    return {"widths": [7] * 26, "s": "a" * 15}


def one_wide(rng):
    # Ten letters of 10 pixels fill a line; the eleventh starts the next.
    return {"widths": [2] * 25 + [10], "s": "z" * 11}


def fifty_letters(rng):
    return {"widths": [2] * 26, "s": "a" * 50}


def long_thin(rng):
    # Every letter is 2 pixels wide, so each line holds fifty letters and the 1000 letters make twenty lines.
    return {"widths": [2] * 26, "s": "z" * 1000}


def max_random(rng):
    return {"widths": _widths(rng), "s": _letters(rng, 1000)}


def max_random_short(rng):
    count = rng.int(1, 50)
    return {"widths": _widths(rng), "s": _letters(rng, count)}


def max_widest(rng):
    # Every letter is 10 pixels wide, so each line holds exactly ten letters.
    return {"widths": [10] * 26, "s": _letters(rng, 1000)}


def max_repeat(rng):
    return {"widths": _widths(rng), "s": "a" * 1000}


def mixed_random(rng):
    return {"widths": _widths(rng), "s": _letters(rng, 300)}
