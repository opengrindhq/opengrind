N = 100_000


def full_fleet(rng):
    return {"people": 1_000_000_000, "capacities": [10_000] * N}


def random_fleet(rng):
    caps = [rng.int(0, 10_000) for _ in range(N)]
    total = sum(caps)
    return {"people": rng.int(total // 2, total), "capacities": caps}
