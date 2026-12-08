def subtract_product_and_sum(n: int) -> int:
    product, total = 1, 0
    while n > 0:
        digit = n % 10
        product *= digit
        total += digit
        n //= 10
    return product - total
