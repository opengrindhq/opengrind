# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_prices(rng):
    prices = []
    floor_sum = 0
    fractional = 0
    for _ in range(N):
        whole = rng.int(0, 10_000)
        frac = rng.int(0, 999)
        prices.append(f"{whole}.{frac:03d}")
        floor_sum += whole
        if frac:
            fractional += 1
    return {"prices": prices, "target": floor_sum + rng.int(0, fractional)}


def max_prices(rng):
    # Every price at the top of its range, with the target at the floor sum.
    return {"prices": ["10000.999"] * N, "target": 10_000 * N}


def half_prices(rng):
    prices = []
    floor_sum = 0
    for _ in range(N):
        whole = rng.int(0, 10_000)
        prices.append(f"{whole}.500")
        floor_sum += whole
    # Exactly half of the prices go up. Each one costs 0.500 either way.
    return {"prices": prices, "target": floor_sum + N // 2}
