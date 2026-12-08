def gen_large_all_equal(rng):
    return {"grid": [[50] * 100 for _ in range(100)]}


def gen_large_random(rng):
    grid = [[rng.int(1, 100) for _ in range(100)] for _ in range(100)]
    return {"grid": grid}


def gen_large_gradients(rng):
    grid = [[(r * 100 + c) % 100 + 1 for c in range(100)] for r in range(100)]
    return {"grid": grid}
