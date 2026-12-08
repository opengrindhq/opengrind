N = 100_000


def random_row(rng):
    k = 10_000
    return {"lengths": [rng.int(1, k) for _ in range(N)], "k": k, "m": rng.int(0, k)}


def short_words(rng):
    return {"lengths": [rng.int(1, 5) for _ in range(N)], "k": 10_000, "m": rng.int(0, 50)}


def unit_row(rng):
    return {"lengths": [1] * N, "k": 10_000, "m": 0}
