def digit_complement(n: int) -> int:
    # Wrong on purpose: builds the answer from the last digit first, so the digits come out reversed.
    result = 0
    while n > 0:
        result = result * 10 + (9 - n % 10)
        n //= 10
    return result
