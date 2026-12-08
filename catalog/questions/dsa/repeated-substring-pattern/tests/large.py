"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10000


def _letters(rng, count):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(count))


def block_repeats(rng):
    # A block of 2,500 letters repeated four times makes the full 10,000 letters.
    return {"s": _letters(rng, 2500) * 4}


def almost_repeat(rng):
    # The same kind of string, with its last letter changed so that it no longer repeats.
    s = _letters(rng, 2500) * 4
    changed = "a" if s[-1] != "a" else "b"
    return {"s": s[:-1] + changed}


def random_letters(rng):
    return {"s": _letters(rng, N)}
