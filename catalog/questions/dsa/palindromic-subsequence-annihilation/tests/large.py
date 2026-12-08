def random_binary(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(12))}


def random_wide(rng):
    letters = "abcdefghijklmnopqrstuvwxyz"
    return {"s": "".join(letters[rng.int(0, 25)] for _ in range(12))}


def mirror_half(rng):
    half = "".join("abc"[rng.int(0, 2)] for _ in range(6))
    return {"s": half + half[::-1]}
