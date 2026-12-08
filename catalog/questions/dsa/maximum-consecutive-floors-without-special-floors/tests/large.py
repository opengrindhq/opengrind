"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_large(rng):
    return {"bottom": 1, "top": 10**9, "special": rng.sample(range(2, 10**9), 100000)}


def rising_large(rng):
    # Special floors every 9,000 floors from 5,000 up, so the widest run is the one above the last special floor, up to the top.
    return {"bottom": 1000, "top": 10**9, "special": [5000 + i * 9000 for i in range(100000)]}


def low_block_large(rng):
    # Every special floor sits near the bottom, so the long run runs from the last one up to the top.
    return {"bottom": 1, "top": 10**9, "special": rng.sample(range(1, 150001), 100000)}
