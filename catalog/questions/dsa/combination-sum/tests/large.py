"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# Thirty values from 11 to 40 keep the number of combinations small, as the statement promises.
WIDE = list(range(11, 41))


def shuffled_wide(rng):
    candidates = list(WIDE)
    rng.shuffle(candidates)
    return {"candidates": candidates, "target": 40}


def random_subset(rng):
    return {"candidates": rng.sample(WIDE, 20), "target": rng.int(30, 40)}


def shuffled_target_37(rng):
    candidates = list(WIDE)
    rng.shuffle(candidates)
    return {"candidates": candidates, "target": 37}
