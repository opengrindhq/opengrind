"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_full(rng):
    positions = sorted(rng.int(0, 10_000) for _ in range(N))
    fees = [rng.int(0, 10**6) for _ in range(N)]
    return {"positions": positions, "fees": fees, "k": N}


def spread_to_limits(rng):
    # Positions run from 0 to 10,000 with even-ish gaps, and the first fee is the largest allowed.
    positions = [i * 10_000 // (N - 1) for i in range(N)]
    fees = [10**6] + [rng.int(0, 10**6) for _ in range(N - 1)]
    return {"positions": positions, "fees": fees, "k": rng.int(2, 9)}


def clumped_positions(rng):
    # Many positions share a value, so groups of equal positions are common.
    positions = sorted(rng.int(0, 20) * 500 for _ in range(N))
    fees = [rng.int(0, 10**6) for _ in range(N)]
    return {"positions": positions, "fees": fees, "k": N - 1}
