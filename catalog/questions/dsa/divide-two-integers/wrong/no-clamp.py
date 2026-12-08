def divide(dividend: int, divisor: int) -> int:
    # Wrong on purpose: the chunk method with the final clamp left out.
    negative = (dividend < 0) != (divisor < 0)
    a, b = abs(dividend), abs(divisor)
    chunks = []
    value, count = b, 1
    while value <= a:
        chunks.append((value, count))
        value <<= 1
        count <<= 1
    quotient = 0
    for value, count in reversed(chunks):
        if a >= value:
            a -= value
            quotient += count
    return -quotient if negative else quotient
