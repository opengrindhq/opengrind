N = 100_000


def random_row(rng):
    return {"numbers": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def twos_row(rng):
    # Each value is two times an odd number, so it has exactly one factor of two.
    return {"numbers": [2 * (2 * rng.int(0, 249_999_999) + 1) for _ in range(N)]}


def fours_row(rng):
    # Each value is four times an odd number, so it has at least two factors of two.
    return {"numbers": [4 * (2 * rng.int(0, 124_999_999) + 1) for _ in range(N)]}
