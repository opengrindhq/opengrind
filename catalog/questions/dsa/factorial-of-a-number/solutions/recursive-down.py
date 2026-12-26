def factorial(n):
    if n == 0:
        return 1
    smaller = n - 1
    rest = factorial(smaller)
    product = n * rest
    return product
