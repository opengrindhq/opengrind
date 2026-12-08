# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_bids(rng):
    # Many bids share a small range, so tie groups are common and some groups are cut short.
    return {'bids': [rng.int(0, 1000) for _ in range(N)], 'requests': [rng.int(0, 10_000) for _ in range(N)], 'stock': rng.int(0, 500_000_000)}


def tied_bids(rng):
    # Every customer bids the same, so one round-robin covers the whole row.
    return {'bids': [1_000_000] * N, 'requests': [rng.int(1, 10_000) for _ in range(N)], 'stock': rng.int(1, 400_000_000)}


def scarce_stock(rng):
    # Distinct bids, every request at the limit, and very little stock: almost everyone is short.
    return {'bids': [rng.int(0, 1_000_000_000) for _ in range(N)], 'requests': [10_000] * N, 'stock': rng.int(0, 1_000_000)}
