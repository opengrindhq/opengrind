def random_square(rng):
    n = rng.int(20, 60)
    return {"grid": [[rng.int(-10**9, 10**9) for _ in range(n)] for _ in range(n)]}


def max_tall(rng):
    return {"grid": [[rng.int(-10**9, 10**9) for _ in range(300)] for _ in range(400)]}


def max_wide(rng):
    return {"grid": [[rng.int(-10**9, 10**9) for _ in range(400)] for _ in range(300)]}


def full_max(rng):
    return {"grid": [[10**9] * 400 for _ in range(400)]}
