def check(args, expected, actual):
    nums = args["nums"]
    if sorted(actual) != sorted(nums):
        return False
    for i in range(len(actual) - 1):
        if i % 2 == 0 and actual[i] > actual[i + 1]:
            return False
        if i % 2 == 1 and actual[i] < actual[i + 1]:
            return False
    return True
