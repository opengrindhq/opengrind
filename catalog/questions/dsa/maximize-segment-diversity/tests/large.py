"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100


def random_row(rng):
    values = [rng.int(1, 1000) for _ in range(N)]
    return {"values": values, "k": rng.int(20, 80)}


def distinct_row(rng):
    # Every value is different and spread up to the limit.
    values = [1 + i * 10_000_000 + rng.int(0, 9_999_998) for i in range(N)]
    rng.shuffle(values)
    return {"values": values, "k": rng.int(2, 30)}


def repeat_row(rng):
    # Only three distinct values, so most parts repeat themselves.
    return {"values": [rng.int(1, 3) for _ in range(N)], "k": rng.int(30, 60)}
