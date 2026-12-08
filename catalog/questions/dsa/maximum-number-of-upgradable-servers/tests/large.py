# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_centers(rng):
    return {'count': [rng.int(0, 10_000) for _ in range(N)], 'upgrade': [rng.int(1, 10_000) for _ in range(N)], 'sell': [rng.int(0, 10_000) for _ in range(N)], 'money': [rng.int(0, 50_000_000) for _ in range(N)]}


def full_centers(rng):
    # Every data center at the top of each range: the largest counts and sales, the cheapest upgrade.
    return {'count': [10_000] * N, 'upgrade': [1] * N, 'sell': [10_000] * N, 'money': [1_000_000_000] * N}


def ramp_centers(rng):
    # Values climb with the index and wrap around, so neighbouring data centers differ.
    return {'count': [i % 10_001 for i in range(N)], 'upgrade': [1 + (i * 7) % 10_000 for i in range(N)], 'sell': [(i * 3) % 10_001 for i in range(N)], 'money': [(i * 10_007) % 1_000_000_001 for i in range(N)]}
