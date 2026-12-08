"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_palindrome(rng):
    half = ''.join([str(rng.int(0, 9)) for _ in range(50000)])
    return {"s": half + half[::-1]}


def sorted_half(rng):
    # The left half is ascending, so the next arrangement changes only its tail.
    digits = [rng.int(0, 9) for _ in range(50000)]
    digits.sort()
    half = ''.join([str(d) for d in digits])
    return {"s": half + half[::-1]}


def all_nines(rng):
    # Every digit is 9: the largest digit, so no larger palindrome exists.
    return {"s": "9" * 100000}
