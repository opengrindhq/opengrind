"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def spread_random(rng):
    # Positions spread across the whole range, with a random window width.
    prizes = sorted(rng.int(1, 10**9) for _ in range(N))
    return {"prize_positions": prizes, "k": rng.int(0, 10**9)}


def dense_cluster(rng):
    # Many prizes packed into a few thousand positions, so many prizes share a spot.
    prizes = sorted(rng.int(1, 3000) for _ in range(N))
    return {"prize_positions": prizes, "k": rng.int(0, 20)}


def distinct_sparse(rng):
    # Distinct positions up to the limit, with zero-width windows.
    prizes = sorted({rng.int(1, 10**9) for _ in range(N)})
    return {"prize_positions": prizes, "k": 0}
