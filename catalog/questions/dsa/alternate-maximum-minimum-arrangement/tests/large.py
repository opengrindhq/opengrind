N = 100_000


def random_odd(rng):
    values = [rng.int(1, 1_000_000_000) for _ in range(N - 1)]
    values.sort()
    return {"arr": values}


def random_even(rng):
    values = [rng.int(1, 1_000_000_000) for _ in range(N)]
    values.sort()
    return {"arr": values}


def spread_row(rng):
    return {"arr": [i * 10_000 + 1 for i in range(N)]}


def few_values(rng):
    values = [rng.int(1, 3) for _ in range(N)]
    values.sort()
    return {"arr": values}
