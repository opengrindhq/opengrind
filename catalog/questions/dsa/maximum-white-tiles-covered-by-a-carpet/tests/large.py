"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
LIMIT = 10**9


def random_tiles(rng):
    # 2 * N distinct points paired in order give N ranges that never overlap; shuffled, so the input is unsorted.
    points = sorted(rng.sample(range(1, LIMIT + 1), 2 * N))
    tiles = [[points[2 * i], points[2 * i + 1]] for i in range(N)]
    rng.shuffle(tiles)
    return {"tiles": tiles, "carpet_len": rng.int(1, LIMIT)}


def spaced_tiles(rng):
    # Ten white tiles every 20,000 tiles, so a carpet of this length reaches only a few ranges at a time.
    tiles = [[20_000 * i + 1, 20_000 * i + 10] for i in range(N)]
    return {"tiles": tiles, "carpet_len": rng.int(5_000, 60_000)}


def huge_carpet(rng):
    # Random ranges across the whole row, with a carpet at least half the row long.
    points = sorted(rng.sample(range(1, LIMIT + 1), 2 * N))
    tiles = [[points[2 * i], points[2 * i + 1]] for i in range(N)]
    rng.shuffle(tiles)
    return {"tiles": tiles, "carpet_len": rng.int(LIMIT // 2, LIMIT)}
