N = 10000


def almost_all_a(rng):
    # Every letter is a except the last one, so the answer is the full length.
    return {"s": "a" * (N - 1) + "b"}


def random_string(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def repeated_block(rng):
    # A random block of 2500 letters, repeated four times.
    block = "".join(chr(97 + rng.int(0, 25)) for _ in range(2500))
    return {"s": block * 4}
