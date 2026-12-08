def divide(dividend: int, divisor: int) -> int:
    negative = (dividend < 0) != (divisor < 0)
    a, b = abs(dividend), abs(divisor)
    # Doubled copies of the divisor that still fit, each with how many divisors it holds.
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
    if negative:
        quotient = -quotient
    return max(-2**31, min(2**31 - 1, quotient))
