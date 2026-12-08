N = 100_000


def random_digits(rng):
    return {"digits": "".join(str(rng.int(0, 9)) for _ in range(N))}


def wrap_digits(rng):
    # Digits count 0 to 9 and start again, so the best triple keeps moving along the string.
    return {"digits": "".join(str(i % 10) for i in range(N))}


def zeros_then_nine(rng):
    # Zeros all the way, then 9, 9, 9 at the very end: the best triple is the last one.
    return {"digits": "0" * (N - 3) + "999"}
