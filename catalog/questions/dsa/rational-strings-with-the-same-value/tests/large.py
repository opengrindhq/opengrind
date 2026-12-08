"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _digits(rng, count):
    return "".join(str(rng.int(0, 9)) for _ in range(count))


def _spelling(rng):
    # A random valid string: integer part of up to four digits, then optionally the non-repeating and repeating parts.
    whole = str(rng.int(0, 9999))
    if rng.int(0, 1) == 0:
        return whole + "." + _digits(rng, rng.int(0, 4)) if rng.int(0, 1) else whole
    non_repeating = _digits(rng, rng.int(0, 4))
    repeating = _digits(rng, rng.int(1, 4))
    return f"{whole}.{non_repeating}({repeating})"


def equal_spellings(rng):
    # The same number written two ways: the repeating block is doubled, which leaves the value unchanged.
    whole = str(rng.int(0, 9999))
    non_repeating = _digits(rng, rng.int(0, 4))
    repeating = _digits(rng, rng.int(1, 2))
    return {"s": f"{whole}.{non_repeating}({repeating})", "t": f"{whole}.{non_repeating}({repeating * 2})"}


def random_spellings(rng):
    return {"s": _spelling(rng), "t": _spelling(rng)}
