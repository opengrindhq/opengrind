"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_cards(rng):
    return {
        "fronts": [rng.int(1, 2000) for _ in range(1000)],
        "backs": [rng.int(1, 2000) for _ in range(1000)],
    }


def all_matched(rng):
    values = [rng.int(1, 2000) for _ in range(1000)]
    return {"fronts": values, "backs": list(values)}


def wide_values(rng):
    return {
        "fronts": rng.sample(list(range(1, 2001)), 1000),
        "backs": rng.sample(list(range(1, 2001)), 1000),
    }
