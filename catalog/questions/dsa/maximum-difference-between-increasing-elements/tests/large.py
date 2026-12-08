def large_increasing(rng):
    return {"nums": [i + 1 for i in range(1000)]}


def large_decreasing(rng):
    return {"nums": [1000 - i for i in range(1000)]}


def large_random(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(1000)]}
