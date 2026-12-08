N = 100_000


def random_grid(rng):
    top = [rng.int(0, 10_000) for _ in range(N)]
    bottom = [rng.int(0, 10_000) for _ in range(N)]
    return {"grid": [top, bottom]}


def rising_grid(rng):
    top = [i * 10_000 // N for i in range(N)]
    bottom = [10_000 - i * 10_000 // N for i in range(N)]
    return {"grid": [top, bottom]}


def full_grid(rng):
    return {"grid": [[10_000] * N, [10_000] * N]}
