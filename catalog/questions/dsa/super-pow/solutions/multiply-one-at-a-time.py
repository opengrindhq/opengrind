def super_pow(a, b):
    exponent = int("".join(str(d) for d in b))
    result = 1
    for _ in range(exponent):
        result = result * a % 1337
    return result
