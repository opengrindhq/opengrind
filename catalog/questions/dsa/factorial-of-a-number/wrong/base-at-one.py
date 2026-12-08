def factorial(n):
    # Wrong on purpose: the base case is 1, so 0 recurses forever.
    if n == 1:
        return 1
    return n * factorial(n - 1)
