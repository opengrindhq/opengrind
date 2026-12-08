"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
PRIME = "2357"


def _prime_start_plain_end(rng):
    # Starts on a prime and ends on a non-prime, so the answer is not zero by default.
    middle = "".join(str(rng.int(1, 9)) for _ in range(N - 2))
    return "3" + middle + "8"


def long_one_piece(rng):
    # One piece, the whole string, with the length rule at its limit: the only split that can count.
    digits = [str(rng.int(1, 9)) for _ in range(N - 2)]
    return {"s": "2" + "".join(digits) + "9", "k": 1, "min_length": N}


def random_long(rng):
    return {"s": _prime_start_plain_end(rng), "k": rng.int(2, 40), "min_length": rng.int(1, 8)}


def twenty_nine_repeat(rng):
    # Every cut that leaves a 2-start and 9-end piece counts, so the answer is large and needs the modulo.
    return {"s": "29" * (N // 2), "k": 250, "min_length": 2}


def random_many_pieces(rng):
    return {"s": _prime_start_plain_end(rng), "k": 100, "min_length": 3}
