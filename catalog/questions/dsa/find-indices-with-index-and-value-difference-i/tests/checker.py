def check(args, expected, actual):
    # Many pairs can be right, so accept any valid pair. The answer is [-1, -1] only when expected says so.
    nums = args["nums"]
    index_difference = args["index_difference"]
    value_difference = args["value_difference"]
    if expected == [-1, -1]:
        return list(actual) == [-1, -1]
    if not isinstance(actual, (list, tuple)) or len(actual) != 2:
        return False
    i, j = actual
    if not (0 <= i < len(nums) and 0 <= j < len(nums)):
        return False
    return abs(i - j) >= index_difference and abs(nums[i] - nums[j]) >= value_difference
