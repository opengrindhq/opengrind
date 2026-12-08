"""Several pairs can work, so this checks the answer rather than matching one. A pair must hold two positions in
range, at least index_difference apart, whose values differ by at least value_difference. [-1, -1] is right only
when the expected answer is also [-1, -1]."""


def check(args, expected, actual):
    if not isinstance(actual, list) or len(actual) != 2:
        return False
    if actual == [-1, -1]:
        return expected == [-1, -1]
    if expected == [-1, -1]:
        return False
    nums = args["nums"]
    if any(not isinstance(p, int) or not 0 <= p < len(nums) for p in actual):
        return False
    i, j = actual
    return abs(i - j) >= args["index_difference"] and abs(nums[i] - nums[j]) >= args["value_difference"]
