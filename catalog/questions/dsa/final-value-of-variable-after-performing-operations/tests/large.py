"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
UP = ["++X", "X++"]
DOWN = ["--X", "X--"]
ANY = UP + DOWN


def all_up(rng):
    return {"operations": [UP[rng.int(0, 1)] for _ in range(N)]}


def all_down(rng):
    return {"operations": [DOWN[rng.int(0, 1)] for _ in range(N)]}


def random_walk(rng):
    return {"operations": [ANY[rng.int(0, 3)] for _ in range(N)]}
