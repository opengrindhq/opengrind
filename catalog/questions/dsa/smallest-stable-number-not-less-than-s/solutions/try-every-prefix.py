import sys

# The prefix can have 100,000 digits, and Python refuses to print integers past 4,300 digits unless told otherwise.
sys.set_int_max_str_digits(0)


def smallest_stable(digits: str, k: int) -> str:
    n = len(digits)
    # The answer can't start with 0, so the smallest prefix is a 1 followed by zeros.
    prefix = 10 ** (k - 1)
    while True:
        repeated = (str(prefix) * (n // k + 1))[:n]
        if repeated >= digits:
            return repeated
        prefix += 1
