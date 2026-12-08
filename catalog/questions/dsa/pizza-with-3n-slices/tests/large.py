"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pizza(rng):
    # The largest pizza the limits allow (498 slices, 166 rounds) or close to it, with random sizes.
    n = rng.int(140, 166)
    return {"slices": [rng.int(1, 1000) for _ in range(3 * n)]}


def full_pizza(rng):
    # Every slice at the largest size: 498 slices, 166 rounds.
    return {"slices": [1000] * 498}


def decreasing_pizza(rng):
    # Sizes fall steadily around the pizza, so the best picks are spread over the whole circle.
    return {"slices": [1000 - i for i in range(498)]}
