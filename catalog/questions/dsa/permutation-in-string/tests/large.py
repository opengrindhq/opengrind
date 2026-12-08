"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def letters(rng, count, low=0, high=25):
    return [chr(97 + rng.int(low, high)) for _ in range(count)]


def small_random(rng):
    return {"s1": "".join(letters(rng, rng.int(1, 6), 0, 3)), "s2": "".join(letters(rng, rng.int(1, 20), 0, 3))}


def no_match(rng):
    # The first string uses every letter, but the second string only has a and b, so no block can match.
    pattern = letters(rng, 5000)
    text = letters(rng, 10000, 0, 1)
    return {"s1": "".join(pattern), "s2": "".join(text)}


def match_at_end(rng):
    # A shuffled copy of the first string sits at the very end of the second string.
    pattern = letters(rng, 5000)
    filler = letters(rng, 5000)
    shuffled = list(pattern)
    rng.shuffle(shuffled)
    return {"s1": "".join(pattern), "s2": "".join(filler + shuffled)}


def whole_string(rng):
    # The second string is a rearrangement of the first, so the whole of it is the match.
    pattern = letters(rng, 10000)
    shuffled = list(pattern)
    rng.shuffle(shuffled)
    return {"s1": "".join(pattern), "s2": "".join(shuffled)}
