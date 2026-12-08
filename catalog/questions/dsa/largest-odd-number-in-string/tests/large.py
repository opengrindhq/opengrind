"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_digits(rng):
    # 100,000 digits with no leading zero, otherwise random.
    digits = [str(rng.int(1, 9))] + [str(rng.int(0, 9)) for _ in range(99_999)]
    return {"num": "".join(digits)}


def even_digits(rng):
    # 100,000 even digits, so no piece is odd.
    digits = [str(rng.int(1, 4) * 2)] + [str(rng.int(0, 4) * 2) for _ in range(99_999)]
    return {"num": "".join(digits)}


def odd_end(rng):
    # 99,999 twos and then one odd digit: the whole string is the answer.
    return {"num": "2" * 99_999 + "7"}
