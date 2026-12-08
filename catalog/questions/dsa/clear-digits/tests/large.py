"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_mix(rng):
    # A digit is only added when a letter is still standing to its left, so every digit can be removed.
    out = []
    standing = 0
    while len(out) < N:
        if standing > 0 and rng.int(0, 2) == 0:
            out.append(str(rng.int(0, 9)))
            standing -= 1
        else:
            out.append(chr(97 + rng.int(0, 25)))
            standing += 1
    return {"s": "".join(out)}


def letters_then_digits(rng):
    # Fifty letters, then fifty digits: each digit takes one of the letters, so nothing is left.
    return {"s": "a" * 50 + "9" * 50}


def pattern(rng):
    # Each block "abc1" loses its own c, so twenty-five blocks leave "ab" repeated twenty-five times.
    return {"s": "abc1" * 25}
