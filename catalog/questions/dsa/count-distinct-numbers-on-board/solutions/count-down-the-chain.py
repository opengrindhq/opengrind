def distinct_integers(n: int) -> int:
    # The number 1 is never written, since `i` must be at least 2. From n the chain reaches every number down to 2.
    if n == 1:
        return 1
    return n - 1
