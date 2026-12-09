"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 1_000_000_000


def size_one_row(rng):
    # Size 1 makes the most chunks, so cutting from the front copies the rest 100,000 times.
    return {"nums": [rng.int(-LIMIT, LIMIT) for _ in range(N)], "size": 1}


def small_chunks_row(rng):
    # 100,000 is not a multiple of 7, so the last chunk is short.
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)], "size": 7}


def one_chunk_row(rng):
    return {"nums": [LIMIT if i % 2 == 0 else -LIMIT for i in range(N)], "size": N}
