"""Generators for the generated tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

PALETTE = [-2, -1, 1, 2, 3, 4, 5, 6, 7, 8, 9]


def _commands(rng, n):
    return [PALETTE[rng.int(0, len(PALETTE) - 1)] for _ in range(n)]


def small_random(rng):
    return {"commands": _commands(rng, 40), "obstacles": [[i // 11 - 5, i % 11 - 5] for i in rng.sample(range(121), 12)]}


def dense_walls(rng):
    # Every wall lies in a 201 x 201 box, a quarter of its cells, so the robot is stopped again and again.
    return {
        "commands": _commands(rng, 10_000),
        "obstacles": [[i // 201 - 100, i % 201 - 100] for i in rng.sample(range(201 * 201), 10_000)],
    }


def scattered_walls(rng):
    # Walls spread over the whole allowed range; most of them the robot never reaches.
    return {
        "commands": _commands(rng, 10_000),
        "obstacles": [[i // 60_001 - 30_000, i % 60_001 - 30_000] for i in rng.sample(range(60_001 * 60_001), 10_000)],
    }


def far_wall(rng):
    # One turn east, then 3,400 moves of nine: the robot would pass x = 30,000, so it stops at x = 29,999.
    return {"commands": [-1] + [9] * 3400, "obstacles": [[30_000, 0]]}
