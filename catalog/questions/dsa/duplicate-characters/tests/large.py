ALPHABET = "abcdefghijklmnopqrstuvwxyz0123456789"
N = 100_000


def random_text(rng):
    return {"s": "".join(ALPHABET[rng.int(0, 35)] for _ in range(N))}


def two_letters(rng):
    return {"s": "ab" * (N // 2)}


def one_letter(rng):
    return {"s": "9" * N}
