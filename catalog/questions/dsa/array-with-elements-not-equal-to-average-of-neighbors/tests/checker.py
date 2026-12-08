def check(args, expected, actual):
    # Many arrangements are right. The answer must use exactly the same numbers, and no middle number may
    # equal the average of its neighbours (checked as 2 * middle against the sum of the neighbours).
    if sorted(actual) != sorted(args["nums"]):
        return False
    return all(2 * actual[i] != actual[i - 1] + actual[i + 1] for i in range(1, len(actual) - 1))
