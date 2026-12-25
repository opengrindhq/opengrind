def super_pow(a, b):
    result = 1
    for digit in b:
        # Wrong on purpose: a digit 0 adds no copy of a, but it still makes the exponent ten times as big.
        if digit == 0:
            continue
        result = pow(result, 10, 1337) * pow(a, digit, 1337) % 1337
    return result
