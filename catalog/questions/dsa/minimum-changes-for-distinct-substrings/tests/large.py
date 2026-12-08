N = 100_000


def random_long(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def same_long(rng):
    return {"s": "z" * N}


def cycle_long(rng):
    return {"s": "".join(chr(97 + i % 26) for i in range(N))}


def short_random(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(26))}
