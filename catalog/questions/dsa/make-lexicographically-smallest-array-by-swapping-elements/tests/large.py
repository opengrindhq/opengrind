"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_random(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "limit": rng.int(1, 20_000)}


def large_one_block(rng):
    # Values spaced exactly 10,000 apart, so every neighbour pair is within the limit: one block.
    values = [1 + i * 10_000 for i in range(N)]
    rng.shuffle(values)
    return {"nums": values, "limit": 10_000}


def large_many_blocks(rng):
    # Values are spread far apart compared with the limit, so most blocks hold a single value.
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "limit": 1_000}


def large_limit_max(rng):
    # The limit is as large as any difference, so every value can reach every other.
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "limit": 1_000_000_000}
