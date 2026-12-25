def factorial(n):
    # Wrong on purpose: the base case is 1, so a call for 0 never stops.
    if n == 1:
        return 1
    return n * factorial(n - 1)
