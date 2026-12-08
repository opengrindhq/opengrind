"""Generators for the large and random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    return {"matrix": [[rng.int(-20, 20) for _ in range(6)] for _ in range(5)]}


def random_grid(rng):
    # 400 by 500 is the largest grid that stays within 200,000 cells, with values spread over the full range.
    return {"matrix": [[rng.int(-10**9, 10**9) for _ in range(500)] for _ in range(400)]}


def tie_grid(rng):
    # Few distinct values, so most rows and columns hold equal cells that must share ranks.
    return {"matrix": [[rng.int(1, 40) for _ in range(500)] for _ in range(400)]}


def extreme_grid(rng):
    # Values hug both ends of the allowed range, so the sort and the ranks see the widest gaps.
    return {"matrix": [[rng.int(-10**9, -10**9 + 5000) if rng.int(0, 1) else rng.int(10**9 - 5000, 10**9)
                        for _ in range(500)] for _ in range(400)]}
