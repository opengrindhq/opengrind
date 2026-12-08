"""Any valid split counts, so this checks the answer rather than matching one. An empty expected answer means no
split works, so the answer must be empty too. Otherwise the answer must hold groups of three that use every value
exactly once and whose largest minus smallest is at most k."""


def check(args, expected, actual):
    nums, k = args["nums"], args["k"]
    if not expected:
        return not actual
    if len(actual) != len(nums) // 3:
        return False
    if any(len(group) != 3 or max(group) - min(group) > k for group in actual):
        return False
    return sorted(v for group in actual for v in group) == sorted(nums)
