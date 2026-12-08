N = 100_000


def random_row(rng):
    return {"colours": [rng.int(1, 10**9) for _ in range(N)], "k": 40000}


def full_row(rng):
    # Every ball the same colour, at the value limit.
    return {"colours": [10**9] * N, "k": 40000}


def rising_row(rng):
    # Every colour different, so each run already holds k colours.
    return {"colours": [i + 1 for i in range(N)], "k": 25000}
