"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_letter(rng):
    return chr(97 + rng.int(0, 25))


def one_letter_run(rng):
    # The full length of 100 with a single letter: the most extra copies one key hold can add.
    return {"word": random_letter(rng) * N}


def random_word(rng):
    return {"word": "".join(random_letter(rng) for _ in range(N))}


def two_letter_word(rng):
    # Only a and b, so long runs of one letter are common.
    return {"word": "".join("a" if rng.int(0, 1) else "b" for _ in range(N))}
