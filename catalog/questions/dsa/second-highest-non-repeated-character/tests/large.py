N = 100_000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def all_same_letter(rng):
    return {"s": "m" * N}


def one_unique_tail(rng):
    # Almost every letter is a, so the only letters that appear once are x, y and z.
    letters = ["a"] * (N - 3) + ["x", "y", "z"]
    rng.shuffle(letters)
    return {"s": "".join(letters)}
