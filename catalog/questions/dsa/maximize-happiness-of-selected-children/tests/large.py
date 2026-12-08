"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 200_000


def random_queue(rng):
    # Random happiness up to the limit, and a long run of picks.
    return {"happiness": [rng.int(1, 100_000_000) for _ in range(N)], "k": rng.int(N // 2, N)}


def all_big(rng):
    # Every child at the limit, and every child picked: each one loses its position's worth of points.
    return {"happiness": [100_000_000] * N, "k": N}


def shallow_ladder(rng):
    # Small happiness values, so the zero floor matters for many children.
    return {"happiness": [rng.int(1, 60_000) for _ in range(N)], "k": rng.int(N // 4, N // 2)}
