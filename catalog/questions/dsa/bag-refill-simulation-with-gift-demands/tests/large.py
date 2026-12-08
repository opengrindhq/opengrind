N = 100_000


def random_bag(rng):
    capacity = rng.int(1, 1_000_000_000)
    threshold = rng.int(1, capacity)
    return {"capacity": capacity, "threshold": threshold, "demands": [rng.int(1, capacity) for _ in range(N)]}


def small_demands(rng):
    # Demands are small, but the threshold is just under capacity, so the bag refills every few demands.
    return {"capacity": 1_000_000_000, "threshold": 999_999_000, "demands": [rng.int(1, 1000) for _ in range(N)]}


def max_demands(rng):
    # Threshold equals capacity, so almost every valid demand triggers a refill.
    return {"capacity": 1_000_000_000, "threshold": 1_000_000_000, "demands": [rng.int(999_999_995, 1_000_000_000) for _ in range(N)]}
