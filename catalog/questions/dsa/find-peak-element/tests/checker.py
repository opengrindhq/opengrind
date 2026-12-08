"""Several peaks can exist, so this checks the index rather than matching one.
The index must be inside the array, and the element there must beat both neighbours (outside cells count as smaller)."""


def check(args, expected, actual):
    nums = args["nums"]
    if isinstance(actual, bool) or not isinstance(actual, int):
        return False
    if not 0 <= actual < len(nums):
        return False
    here = nums[actual]
    left_ok = actual == 0 or here > nums[actual - 1]
    right_ok = actual == len(nums) - 1 or here > nums[actual + 1]
    return left_ok and right_ok
