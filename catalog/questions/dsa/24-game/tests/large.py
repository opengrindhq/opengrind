"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_cards(rng):
    # Four cards from the full range 1 to 9, drawn with the test's seed.
    return {"cards": [rng.int(1, 9) for _ in range(4)]}
