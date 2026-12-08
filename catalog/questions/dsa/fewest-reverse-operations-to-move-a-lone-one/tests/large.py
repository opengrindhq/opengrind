"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_banned(rng):
    # A random start, about fifty banned cells, and a random block length.
    p = rng.int(0, N - 1)
    banned = [x for x in rng.sample(range(N), 60) if x != p][:50]
    return {"n": N, "p": p, "banned": banned, "k": rng.int(1, N)}


def chain_k2(rng):
    # Blocks of two only move the 1 one cell at a time, so the search goes as deep as the row is long.
    return {"n": N, "p": rng.int(0, N - 1), "banned": [], "k": 2}


def half_window(rng):
    # Blocks cover half the row, so each cell has many blocks to try.
    p = N // 2 - 1
    banned = [x for x in rng.sample(range(N), 9) if x != p][:8]
    return {"n": N, "p": p, "banned": banned, "k": N // 2}
