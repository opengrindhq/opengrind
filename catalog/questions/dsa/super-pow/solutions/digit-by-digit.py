def super_pow(a, b):
    result = 1  # a raised to the exponent read so far
    for digit in b:
        # the exponent becomes 10 * exponent + digit: ten old results, and digit new copies of a
        tens = pow(result, 10, 1337)
        extra = pow(a, digit, 1337)
        result = tens * extra % 1337
    return result
