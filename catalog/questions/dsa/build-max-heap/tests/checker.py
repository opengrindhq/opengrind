def check(args, expected, actual):
    # Many arrangements are max-heaps. Accept any arrangement of the input that has the heap property.
    if sorted(actual) != sorted(args["arr"]):
        return False
    n = len(actual)
    for i in range(n):
        for child in (2 * i + 1, 2 * i + 2):
            if child < n and actual[i] < actual[child]:
                return False
    return True
