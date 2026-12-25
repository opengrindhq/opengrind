def super_pow(a, b):
    exponent = int("".join(str(d) for d in b))
    result = 1
    for used in range(exponent):
        product = result * a
        result = product % 1337  # keep only what is left after the whole 1337s
    return result
