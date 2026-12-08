def check(args, expected, actual):
    # Many arrangements are right, so check the values and the zigzag rule rather than one exact answer.
    if sorted(actual) != sorted(expected):
        return False
    return all(actual[i] < actual[i + 1] if i % 2 == 0 else actual[i] > actual[i + 1]
               for i in range(len(actual) - 1))
