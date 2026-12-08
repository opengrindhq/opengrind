N = 2000


def random_pool(rng):
    return {"capacities": [rng.int(0, 10 ** 9) for _ in range(N)], "deployment_size": 1000, "budget": rng.int(0, 10 ** 9)}


def tight_budget(rng):
    return {"capacities": [rng.int(0, 10 ** 6) for _ in range(N)], "deployment_size": 300, "budget": rng.int(0, 10 ** 6)}


def full_pool(rng):
    return {"capacities": [10 ** 9] * N, "deployment_size": N, "budget": 10 ** 9}
