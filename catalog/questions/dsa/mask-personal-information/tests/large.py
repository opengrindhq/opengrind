"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"


def random_letters(rng, count):
    return "".join(LETTERS[rng.int(0, 51)] for _ in range(count))


def random_email(rng):
    # 30 letters, an @, then a 6-letter and a 2-letter domain with one dot: forty characters in all.
    return {"s": random_letters(rng, 30) + "@" + random_letters(rng, 6) + "." + random_letters(rng, 2)}


def random_phone(rng):
    # Thirteen digits: a three-digit country code and a ten-digit local number, in the longest format (19 characters).
    d = [str(rng.int(0, 9)) for _ in range(13)]
    return {"s": "+" + "".join(d[0:3]) + " (" + "".join(d[3:6]) + ") " + "".join(d[6:9]) + "-" + "".join(d[9:13])}
