"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def large_random_wall(rng):
    x = rng.int(0, 2_000)
    pool = [v for v in range(1, 2_001) if v != x]
    return {
        "forbidden": rng.sample(pool, 1_000),
        "a": rng.int(1, 2_000),
        "b": rng.int(1, 2_000),
        "x": x,
    }


def large_random_pair(rng):
    # Short jumps, so the bug can wander a long way before it finds home.
    x = rng.int(1, 2_000)
    pool = [v for v in range(1, 2_001) if v != x]
    return {
        "forbidden": rng.sample(pool, 1_000),
        "a": rng.int(1, 50),
        "b": rng.int(1, 50),
        "x": x,
    }


def large_even_wall(rng):
    # Every even spot is forbidden and both jumps are even: the bug never leaves spot 0 to an odd spot.
    x = 2 * rng.int(0, 999) + 1
    return {"forbidden": [2 * i for i in range(1, 1_001)], "a": 2, "b": 2, "x": x}


def large_deep_random(rng):
    # One forbidden spot out of the way, and tiny forward jumps: home is far down the line.
    return {"forbidden": [2_000], "a": 1, "b": 2_000, "x": rng.int(1_000, 1_999)}
