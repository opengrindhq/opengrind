def _cost(nums: list[int], sign: int) -> int:
    # Wrong on purpose: every drop is fixed by raising the later number, never by lowering an earlier one.
    total = 0
    last = sign * nums[0]
    for x in nums:
        y = sign * x
        if y < last:
            total += last - y
        else:
            last = y
    return total


def min_operations(nums: list[int]) -> int:
    return min(_cost(nums, 1), _cost(nums, -1))
