"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def mixed_coins(rng):
    # Fifteen distinct coins from 1 to 25 and a k in the top half of the 32-bit range.
    return {"coins": rng.sample(range(1, 26), 15), "k": rng.int(1_500_000_000, 2_000_000_000)}


def high_k_coins(rng):
    # Fifteen coins without the 1, and k at the very top of the limit.
    return {"coins": rng.sample(range(2, 26), 15), "k": rng.int(1_990_000_000, 2_000_000_000)}


def big_coins(rng):
    # Fifteen coins from the top of the range, so the answers run past 32 bits.
    return {"coins": rng.sample(range(10, 26), 15), "k": rng.int(1_000_000_000, 1_500_000_000)}
