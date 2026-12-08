def big_random(rng):
    return {"x": rng.int(1, 1_000_000_000), "y": rng.int(1, 1_000_000_000)}


def big_odd_start(rng):
    # An odd start and the largest even target: a step-by-step walk takes about 5 * 10^8 steps.
    return {"x": 1, "y": 1_000_000_000}


def big_unreachable(rng):
    x = rng.int(2, 1_000_000_000)
    return {"x": x, "y": x - 1}
