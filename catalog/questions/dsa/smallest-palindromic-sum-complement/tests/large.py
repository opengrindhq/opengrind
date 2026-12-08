def big_random(rng):
    return {"x": rng.int(100_000_000, 1_000_000_000)}


def high_bit(rng):
    return {"x": (1 << 29) + rng.int(0, 1000)}
