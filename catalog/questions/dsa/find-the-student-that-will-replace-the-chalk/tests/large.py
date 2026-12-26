"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def big_rounds(rng):
    # Every student uses one piece and there are 999,999,999 pieces: about ten thousand full trips.
    return {"chalk": [1] * N, "k": 999_999_999}


def random_class(rng):
    return {"chalk": [rng.int(1, 100_000) for _ in range(N)], "k": rng.int(1, 1_000_000_000)}


def near_limit(rng):
    # Heavy chalk use: one trip alone uses about ten billion pieces, past the 32-bit range.
    return {"chalk": [rng.int(99_000, 100_000) for _ in range(N)], "k": rng.int(900_000_000, 1_000_000_000)}


def wide_trip(rng):
    # One trip uses five billion pieces. Kept in 32 bits it wraps to about 705 million, less than k.
    return {"chalk": [100_000] * 50_000, "k": 1_000_000_000}
