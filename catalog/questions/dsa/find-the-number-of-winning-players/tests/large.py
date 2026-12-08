"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_game(rng):
    # Ten players and the full hundred balls, each with a random player and color.
    pick = [[rng.int(0, 9), rng.int(0, 10)] for _ in range(100)]
    return {"n": 10, "pick": pick}


def one_color_game(rng):
    # Every ball is color 7, so the winners depend only on how many balls each player took.
    pick = [[rng.int(0, 9), 7] for _ in range(100)]
    return {"n": 10, "pick": pick}
