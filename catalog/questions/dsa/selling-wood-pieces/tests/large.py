"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_big(rng):
    # The full 200 by 200 board, with 20,000 shapes priced at random up to 10^6.
    shapes = [(h, w) for h in range(1, 201) for w in range(1, 201)]
    chosen = rng.sample(shapes, 20_000)
    return {"m": 200, "n": 200, "prices": [[h, w, rng.int(1, 1_000_000)] for h, w in chosen]}


def cheap_wide(rng):
    # A 200 by 150 board with many shapes priced low, so the same prices repeat often.
    shapes = [(h, w) for h in range(1, 201) for w in range(1, 151)]
    chosen = rng.sample(shapes, 2_000)
    return {"m": 200, "n": 150, "prices": [[h, w, rng.int(1, 10)] for h, w in chosen]}
