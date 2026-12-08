# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_boots(rng):
    p = rng.int(1, 99)
    x = rng.int(0, 100)
    # The limit of the chance is 100 / (300 - p); avoid the exact ties p = 50, x = 40.
    if p == 50 and x == 40:
        x = 41
    return {"n": rng.int(90000, 100000), "p": p, "x": x}


def all_two_jumps(rng):
    return {"n": 100000, "p": 100, "x": 99}


def all_three_jumps(rng):
    return {"n": 100000, "p": 0, "x": 33}
