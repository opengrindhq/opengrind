"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    # Heights and both budgets drawn at random across their full ranges.
    heights = [rng.int(1, 1_000_000) for _ in range(N)]
    return {"heights": heights, "bricks": rng.int(0, 1_000_000_000), "ladders": rng.int(0, N)}


def rising_row(rng):
    # Every step is a climb of exactly 10, with no bricks and half as many ladders as climbs.
    return {"heights": [1 + 10 * i for i in range(N)], "bricks": 0, "ladders": 50_000}


def zigzag_row(rng):
    # Low and high walls alternate, so every second step is a climb of 999,999 and no ladders are left.
    return {"heights": [1 if i % 2 == 0 else 1_000_000 for i in range(N)], "bricks": 1_000_000_000, "ladders": 0}
