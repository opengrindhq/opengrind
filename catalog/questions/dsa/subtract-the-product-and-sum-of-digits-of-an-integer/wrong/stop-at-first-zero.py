def subtract_product_and_sum(n: int) -> int:
    # Wrong on purpose: quits at the first zero digit, so the digits to its left never reach the sum.
    product, total = 1, 0
    while n > 0:
        digit = n % 10
        if digit == 0:
            product = 0
            break
        product *= digit
        total += digit
        n //= 10
    return product - total
