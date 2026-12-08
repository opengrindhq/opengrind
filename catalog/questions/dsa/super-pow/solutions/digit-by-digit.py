def super_pow(a, b):
    result = 1  # a raised to the exponent read so far
    for digit in b:
        # exponent becomes 10 * exponent + digit, so the power is the tenth power times a^digit
        result = pow(result, 10, 1337) * pow(a, digit, 1337) % 1337
    return result
