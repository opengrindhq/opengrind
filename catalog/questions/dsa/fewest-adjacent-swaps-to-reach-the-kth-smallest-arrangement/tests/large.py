"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_digits(rng):
    # 1000 random digits, with k at its largest.
    return {"num": "".join(str(rng.int(0, 9)) for _ in range(1000)), "k": 1000}


def few_digits(rng):
    # 1000 random digits from 0 to 3: many repeats.
    return {"num": "".join(str(rng.int(0, 3)) for _ in range(1000)), "k": 1000}


def lone_digit(rng):
    # 999 ones and one 2 at the end: the 999th larger arrangement moves the 2 to the front.
    return {"num": "1" * 999 + "2", "k": 999}
