"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mixed(rng):
    # Digits, spaces and dashes at random, always 100 characters long, with at least two digits.
    chars = []
    for _ in range(100):
        k = rng.int(0, 11)
        chars.append(str(k) if k < 10 else (" " if k == 10 else "-"))
    if sum(c.isdigit() for c in chars) < 2:
        chars[0], chars[1] = "1", "2"
    return {"number": "".join(chars)}


def all_digits(rng):
    return {"number": "1234567890" * 10}


def spaced_nines(rng):
    return {"number": "9 " * 50}
