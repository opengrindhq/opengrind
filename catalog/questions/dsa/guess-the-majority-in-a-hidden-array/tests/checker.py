def check(args, expected, actual):
    # Any index holding the most common value is right. When zeros and ones tie, only -1 is right.
    bits = args["reader"]
    ones = sum(bits)
    zeros = len(bits) - ones
    if ones == zeros:
        return actual == -1
    majority = 1 if ones > zeros else 0
    return isinstance(actual, int) and 0 <= actual < len(bits) and bits[actual] == majority
