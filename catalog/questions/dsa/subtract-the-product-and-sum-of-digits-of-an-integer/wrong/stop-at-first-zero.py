def subtract_product_and_sum(n: int) -> int:
    # Wrong on purpose: stops at the first 0, so the digits before it in the number never reach the sum.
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
