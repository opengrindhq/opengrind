def subtract_product_and_sum(n: int) -> int:
    # Wrong on purpose: zero digits are left out of the product.
    product, total = 1, 0
    while n > 0:
        digit = n % 10
        if digit:
            product *= digit
        total += digit
        n //= 10
    return product - total
