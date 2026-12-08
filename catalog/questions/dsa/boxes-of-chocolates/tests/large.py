N = 100_000


def random_row(rng):
    return {"boxes": [rng.int(0, 10_000) for _ in range(N)], "k": rng.int(1, 10_000)}


def rising_row(rng):
    return {"boxes": [i * 10_000 // N for i in range(N)], "k": 9973}


def full_row(rng):
    return {"boxes": [10_000] * N, "k": 10_000}
