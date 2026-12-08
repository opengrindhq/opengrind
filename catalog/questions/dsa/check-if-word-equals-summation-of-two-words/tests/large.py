"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def word_of(value):
    # Eight letters, one per digit of the value, with leading zeros as 'a'.
    return "".join(chr(97 + int(d)) for d in str(value).zfill(8))


def big_true(rng):
    a = rng.int(0, 49_999_999)
    b = rng.int(0, 49_999_999)
    return {"first_word": word_of(a), "second_word": word_of(b), "target_word": word_of(a + b)}


def big_off_by_one(rng):
    a = rng.int(0, 49_999_999)
    b = rng.int(0, 49_999_999)
    return {"first_word": word_of(a), "second_word": word_of(b), "target_word": word_of(a + b + 1)}


def random_letters(rng):
    def word():
        return "".join(chr(97 + rng.int(0, 9)) for _ in range(8))
    return {"first_word": word(), "second_word": word(), "target_word": word()}
