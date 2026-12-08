N = 5


def random_grid(rng):
    return {"grid": [[rng.int(0, 9) for _ in range(N)] for _ in range(N)]}


def high_grid(rng):
    return {"grid": [[rng.int(5, 9) for _ in range(N)] for _ in range(N)]}
