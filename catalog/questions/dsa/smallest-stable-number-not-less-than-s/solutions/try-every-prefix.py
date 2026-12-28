def smallest_stable(digits: str, k: int) -> str:
    n = len(digits)
    # The answer can't start with 0, so the smallest prefix is a 1 followed by zeros.
    prefix = 10 ** (k - 1)
    while True:
        repeated = (str(prefix) * (n // k + 1))[:n]
        if repeated >= digits:
            return repeated
        prefix += 1
