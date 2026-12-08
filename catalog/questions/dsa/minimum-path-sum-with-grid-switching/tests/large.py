N = 200


def random_grids(rng):
    grid1 = [[rng.int(0, 10_000) for _ in range(N)] for _ in range(N)]
    grid2 = [[rng.int(0, 10_000) for _ in range(N)] for _ in range(N)]
    return {"grid1": grid1, "grid2": grid2, "switch_cost": rng.int(0, 10_000)}


def full_limit(rng):
    return {"grid1": [[10_000] * N for _ in range(N)], "grid2": [[10_000] * N for _ in range(N)], "switch_cost": 10_000}


def cheap_band(rng):
    # Top half is cheap in grid 1 and dear in grid 2; the bottom half is the other way round.
    top = N // 2
    grid1 = [[rng.int(0, 50) if r < top else rng.int(5_000, 10_000) for _ in range(N)] for r in range(N)]
    grid2 = [[rng.int(5_000, 10_000) if r < top else rng.int(0, 50) for _ in range(N)] for r in range(N)]
    return {"grid1": grid1, "grid2": grid2, "switch_cost": rng.int(0, 100)}
