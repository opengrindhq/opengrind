def random_extreme(rng):
    return {"px": rng.int(-10000, 10000), "py": rng.int(-10000, 10000), "ax": rng.int(-10000, 10000), "ay": rng.int(-10000, 10000), "bx": rng.int(-10000, 10000), "by": rng.int(-10000, 10000)}


def random_coincident(rng):
    x = rng.int(-10000, 10000)
    y = rng.int(-10000, 10000)
    return {"px": rng.int(-10000, 10000), "py": rng.int(-10000, 10000), "ax": x, "ay": y, "bx": x, "by": y}
