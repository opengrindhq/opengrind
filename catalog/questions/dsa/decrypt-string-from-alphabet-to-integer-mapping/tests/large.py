"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def mixed_codes(rng):
    # Random mix of single digits 1-9 and codes 10# to 26#, packed up to the 1000-character limit.
    parts = []
    size = 0
    while True:
        if rng.int(0, 1) == 0:
            part = str(rng.int(1, 9))
        else:
            part = str(rng.int(10, 26)) + "#"
        if size + len(part) > 1000:
            break
        parts.append(part)
        size += len(part)
    return {"s": "".join(parts)}


def all_twenty_sixes(rng):
    # 333 codes of 26#: 999 characters, every letter the largest one.
    return {"s": "26#" * 333}


def all_nines(rng):
    # 1000 single nines: the longest input, all one letter.
    return {"s": "9" * 1000}
