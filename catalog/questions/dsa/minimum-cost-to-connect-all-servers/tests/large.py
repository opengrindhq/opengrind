# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_servers(rng):
    return {"servers": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def random_servers_small(rng):
    # Values from 0 to 50 only, so most servers share a value with another.
    return {"servers": [rng.int(0, 50) for _ in range(N)]}


def rising_servers(rng):
    # Values rise steadily, 10,000 apart, and stay under the limit.
    return {"servers": [i * 10_000 for i in range(N)]}
