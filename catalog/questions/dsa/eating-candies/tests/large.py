N = 100_000


def random_row(rng):
    return {"sizes": [rng.int(1, 10_000) for _ in range(N)]}


def all_max_row(rng):
    # Every candy at the limit, so each move has to take more candies than the last.
    return {"sizes": [10_000] * N}


def rising_row(rng):
    # Sizes climb from 1 to 10,000 in order.
    return {"sizes": [i * 10_000 // N + 1 for i in range(N)]}


def huge_then_tiny(rng):
    # The first candy is as large as 10,000 tiny ones, so every later move takes more than 10,000 candies.
    return {"sizes": [10_000] + [1] * (N - 1)}
