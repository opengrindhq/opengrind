"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def big_pile(rng):
    # The most candies for the largest row: the gifts keep growing for tens of thousands of gifts.
    return {"candies": 10 ** 9, "num_people": 1000}


def random_pile(rng):
    # A very large pile, shared by a long row of people chosen at random.
    return {"candies": rng.int(10 ** 8, 10 ** 9), "num_people": rng.int(500, 1000)}


def random_crowd(rng):
    # Any pile up to a million, and any row size up to the limit.
    return {"candies": rng.int(1, 10 ** 6), "num_people": rng.int(1, 1000)}
