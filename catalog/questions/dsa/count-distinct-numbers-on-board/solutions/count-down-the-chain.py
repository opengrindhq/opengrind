def distinct_integers(n: int) -> int:
    # No number ever writes 1, since x % 1 is 0. From n the chain reaches every number down to 2.
    if n == 1:
        return 1
    return n - 1
