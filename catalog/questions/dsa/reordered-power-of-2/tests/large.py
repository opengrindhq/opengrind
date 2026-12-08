"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""


def shuffled_power(rng):
    # A random power of two, its digits shuffled, with no leading zero: the answer is true.
    digits = list(str(1 << rng.int(0, 29)))
    rng.shuffle(digits)
    while digits[0] == "0":
        rng.shuffle(digits)
    return {"n": int("".join(digits))}


def shuffled_big(rng):
    digits = list(str(1 << rng.int(26, 29)))
    rng.shuffle(digits)
    while digits[0] == "0":
        rng.shuffle(digits)
    return {"n": int("".join(digits))}


def random_nine(rng):
    return {"n": rng.int(100000000, 999999999)}
