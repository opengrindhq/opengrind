"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_moves(rng):
    path = "".join("l" if rng.int(0, 1) == 0 else "r" for _ in range(1000))
    return {"path": path, "start": rng.int(0, 999), "goal": rng.int(0, 999), "limit": 1000}


def all_right(rng):
    # Every letter is r, so only one distinct move list reaches 999; the walk uses the whole line.
    return {"path": "r" * 1000, "start": 0, "goal": 999, "limit": 1000}


def alternating_wide(rng):
    # Alternating letters give a huge number of distinct move lists, so the answer is taken modulo 1000000007.
    return {"path": "rl" * 500, "start": 500, "goal": 501, "limit": 1000}
