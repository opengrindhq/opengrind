"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_machines(rng):
    return {"times": [rng.int(1, 10**9) for _ in range(N)], "orders": rng.int(1, 10**9)}


def big_times(rng):
    # Every machine is slow, so the answer is near 10^9 days.
    return {"times": [rng.int(10**9 - 1000, 10**9) for _ in range(N)], "orders": rng.int(10**4, 10**5)}


def max_orders(rng):
    # The largest order count on very fast machines.
    return {"times": [rng.int(1, 3) for _ in range(N)], "orders": 10**9}
