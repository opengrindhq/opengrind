N = 100_000


def random_digits(rng):
    return {"s": "".join(str(rng.int(1, 9)) for _ in range(N))}


def all_ones_run(rng):
    return {"s": "1" * N}


def twenty_six_run(rng):
    return {"s": "26" * (N // 2)}
