"""Several runs can add up to the target, so this checks the answer rather than matching one. The answer must be
two positions, start and end, with 0 <= start <= end inside the array, whose values add up to the target. The
answer is [-1, -1] only when no run does, which the expected answer says."""


def check(args, expected, actual):
    if type(actual) is not list or len(actual) != 2:
        return False
    if actual == [-1, -1]:
        return expected == [-1, -1]
    if expected == [-1, -1]:
        return False
    nums, target = args["nums"], args["target"]
    start, end = actual
    if type(start) is not int or type(end) is not int:
        return False
    if not (0 <= start <= end < len(nums)):
        return False
    return sum(nums[start:end + 1]) == target
