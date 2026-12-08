"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def ten_digits_by_seven(rng):
    # The longest numbers, with a divisor that keeps about one palindrome in seven.
    return {"n": 10, "k": 7}


def ten_digits_by_nine(rng):
    # The longest numbers, with a divisor whose palindromes need digit sums that are multiples of 9.
    return {"n": 10, "k": 9}


def ten_digits_by_four(rng):
    # The longest numbers, with a divisor that keeps about one palindrome in four.
    return {"n": 10, "k": 4}
