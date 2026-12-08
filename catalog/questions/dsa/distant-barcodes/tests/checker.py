from collections import Counter


def check(args, expected, actual):
    # Any row is right as long as it uses the same barcodes and no two neighbours are equal.
    barcodes = args["barcodes"]
    if not isinstance(actual, list) or Counter(actual) != Counter(barcodes):
        return False
    return all(actual[i] != actual[i + 1] for i in range(len(actual) - 1))
