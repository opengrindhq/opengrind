def sum_or_product(n: int, q: int) -> int:
    # Wrong on purpose: the modulus is 10^9 instead of 10^9 + 7.
    if q == 1:
        return n * (n + 1) // 2
    product = 1
    for k in range(2, n + 1):
        full = product * k
        product = full % 1000000000
    return product
