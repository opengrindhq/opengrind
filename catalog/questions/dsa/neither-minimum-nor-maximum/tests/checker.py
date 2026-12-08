def check(args, expected, actual):
    # Many answers are right, so accept any value that is strictly between the smallest and the largest.
    nums = args["nums"]
    if expected == -1:
        return actual == -1
    return actual in nums and actual not in (min(nums), max(nums))
