"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_ghosts(rng):
    return {
        "ghosts": [[rng.int(-10000, 10000), rng.int(-10000, 10000)] for _ in range(100)],
        "target": [rng.int(-10000, 10000), rng.int(-10000, 10000)],
    }


def far_pack(rng):
    # One hundred ghosts stacked on a corner far from the target, the most ghosts allowed.
    return {"ghosts": [[-10000, -10000] for _ in range(100)], "target": [9999, 10000]}


def tie_last(rng):
    # Ninety-nine ghosts well away, then one ghost exactly as far from the target as you are.
    return {
        "ghosts": [[-10000, 10000] for _ in range(99)] + [[6000, -6000]],
        "target": [6000, 4000],
    }
