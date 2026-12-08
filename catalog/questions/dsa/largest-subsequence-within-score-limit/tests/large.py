# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    return {"values": [rng.int(0, 10_000) for _ in range(N)], "limit": 500_000_000}


def rising_row(rng):
    # Values climb steadily from 0 to just under 10,000.
    return {"values": [i * 10_000 // N for i in range(N)], "limit": 900_000_000}


def full_row(rng):
    # Every value at the limit, with the largest allowed budget.
    return {"values": [10_000] * N, "limit": 1_000_000_000}
