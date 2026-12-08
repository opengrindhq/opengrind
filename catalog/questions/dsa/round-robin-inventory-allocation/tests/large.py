# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_market(rng):
    ids = list(range(1, N + 1))
    rng.shuffle(ids)
    times = list(range(N))
    rng.shuffle(times)
    return {
        "customer_ids": ids,
        "quantities": [rng.int(0, 10**9) for _ in range(N)],
        "bids": [rng.int(0, 10**9) for _ in range(N)],
        "times": times,
        "inventory": rng.int(0, 10**9),
    }


def full_stock(rng):
    # The stock covers every request, so nobody goes without.
    ids = list(range(1, N + 1))
    rng.shuffle(ids)
    times = list(range(N))
    rng.shuffle(times)
    return {
        "customer_ids": ids,
        "quantities": [rng.int(1, 1_000) for _ in range(N)],
        "bids": [rng.int(0, 10**9) for _ in range(N)],
        "times": times,
        "inventory": 10**9,
    }


def scarce_stock(rng):
    # Every customer asks for the maximum, but there is far less stock than customers.
    ids = list(range(1, N + 1))
    rng.shuffle(ids)
    times = list(range(N))
    rng.shuffle(times)
    return {
        "customer_ids": ids,
        "quantities": [10**9] * N,
        "bids": [rng.int(0, 10**9) for _ in range(N)],
        "times": times,
        "inventory": rng.int(1, N - 1),
    }
