"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_walk(rng):
    security = [rng.int(0, 100_000) for _ in range(N)]
    return {"security": security, "time": rng.int(1, 300)}


def plateau(rng):
    # Every day has the same guard count, so every day with room on both sides is good.
    return {"security": [50_000] * N, "time": 30_000}


def valley(rng):
    # Guards fall to the middle day and rise again, so only the middle day has a falling side and a rising side.
    return {"security": [abs(i - 50_000) for i in range(N)], "time": 40_000}
